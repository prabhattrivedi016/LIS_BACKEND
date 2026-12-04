<#
.SYNOPSIS
    Creates / updates the LIS database: every migration in order, then every stored procedure.

.DESCRIPTION
    1. Creates the database if it does not exist.
    2. Runs Database\Migrations\*.sql in name order (000, 001, ...). Each migration is re-runnable.
    3. Runs Database\StoredProcedures\*.sql (CREATE OR ALTER).
    4. Optional: with -AdminUserName and -AdminPassword, creates the first center and admin user
       (only when UserMaster is empty), so a new installation can log in.
    Stops at the first error. Safe to run again after every pull.

.EXAMPLE
    # new system: database + tables + SPs + first admin
    .\Database\Deploy.ps1 -AdminUserName admin -AdminPassword 'Choose@StrongPassword1'

.EXAMPLE
    # existing system, after pulling new code
    .\Database\Deploy.ps1

.EXAMPLE
    # another server / database, SQL login instead of Windows login
    .\Database\Deploy.ps1 -Server 'DBSERVER\SQLEXPRESS' -Database LISDB -SqlUser sa -SqlPassword '...'
#>
[CmdletBinding()]
param(
    [string] $Server = 'localhost',
    [string] $Database = 'LISDB',
    [string] $SqlUser,                 # empty = Windows authentication
    [string] $SqlPassword,
    [string] $AdminUserName,
    [string] $AdminPassword,
    [string] $CenterName = 'Main Center'
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) {
    throw 'sqlcmd was not found. Install "sqlcmd" (https://aka.ms/sqlcmd) and open a new terminal.'
}
if ($Database -notmatch '^[A-Za-z0-9_]{1,100}$') {
    throw "Database name '$Database' may only contain letters, digits and _."
}
if (($AdminUserName -and -not $AdminPassword) -or ($AdminPassword -and -not $AdminUserName)) {
    throw 'Give both -AdminUserName and -AdminPassword, or neither.'
}
if ($AdminUserName -and $AdminUserName -notmatch '^[A-Za-z0-9._@-]{3,50}$') {
    throw 'AdminUserName must be 3-50 characters: letters, digits, . _ - @'
}
if ($AdminPassword -and $AdminPassword.Length -lt 8) {
    throw 'AdminPassword must be at least 8 characters.'
}
if ($CenterName -notmatch "^[^'`$]{1,250}$") {
    throw 'CenterName must be 1-250 characters without quotes or $.'
}

# Common sqlcmd arguments: -b stop on error, -C trust the server certificate,
# -I QUOTED_IDENTIFIER ON (needed by the filtered indexes / Doctor Master SPs).
$auth = if ($SqlUser) { @('-U', $SqlUser, '-P', $SqlPassword) } else { @('-E') }
$base = @('-S', $Server) + $auth + @('-C', '-b', '-I')

function Invoke-SqlFile([string] $file, [string[]] $extra = @()) {
    & sqlcmd @base -d $Database -i $file @extra
    if ($LASTEXITCODE -ne 0) { throw "Failed: $file (sqlcmd exit code $LASTEXITCODE)" }
}

# ASP.NET Core Identity PasswordHasher v3 format (same as the API): 0x01, PRF = HMACSHA512,
# 100000 iterations, 16 byte salt, 32 byte subkey; all header numbers big-endian; base64.
function New-PasswordHash([string] $password) {
    $salt = New-Object byte[] 16
    [System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($salt)
    $iterations = 100000
    $kdf = New-Object System.Security.Cryptography.Rfc2898DeriveBytes(
        $password, $salt, $iterations, [System.Security.Cryptography.HashAlgorithmName]::SHA512)
    $subkey = $kdf.GetBytes(32)

    $out = New-Object System.Collections.Generic.List[byte]
    $out.Add(0x01)
    foreach ($n in @(2, $iterations, 16)) {          # prf (2 = HMACSHA512), iterations, salt size
        $b = [BitConverter]::GetBytes([uint32] $n)
        if ([BitConverter]::IsLittleEndian) { [Array]::Reverse($b) }
        $out.AddRange([byte[]] $b)
    }
    $out.AddRange([byte[]] $salt)
    $out.AddRange([byte[]] $subkey)
    return [Convert]::ToBase64String($out.ToArray())
}

Write-Host "== Server $Server, database $Database" -ForegroundColor Cyan

# 1. database
& sqlcmd @base -d master -Q "IF DB_ID(N'$Database') IS NULL BEGIN CREATE DATABASE [$Database]; PRINT 'Created database $Database.'; END"
if ($LASTEXITCODE -ne 0) { throw "Could not connect to $Server or create $Database." }

# 2. migrations, in name order
$migrations = Get-ChildItem (Join-Path $root 'Migrations\*.sql') | Sort-Object Name
foreach ($f in $migrations) {
    Write-Host "migration  $($f.Name)"
    Invoke-SqlFile $f.FullName
}

# 3. stored procedures
$procs = Get-ChildItem (Join-Path $root 'StoredProcedures\*.sql') | Sort-Object Name
foreach ($f in $procs) {
    Write-Host "procedure  $($f.Name)"
    Invoke-SqlFile $f.FullName
}

# 4. first admin (only when UserMaster is empty)
if ($AdminUserName) {
    Write-Host 'seed       first admin user'
    # sqlcmd reads $(Name) variables from environment variables; passing them with -v breaks
    # on Windows PowerShell 5.1 when a value contains '=' (base64) or a space.
    $env:AdminUserName = $AdminUserName
    $env:AdminPasswordHash = New-PasswordHash $AdminPassword
    $env:CenterName = $CenterName
    try {
        Invoke-SqlFile (Join-Path $root 'Seed\FirstAdmin.sql')
    }
    finally {
        Remove-Item Env:AdminUserName, Env:AdminPasswordHash, Env:CenterName -ErrorAction SilentlyContinue
    }
}

Write-Host "== Done: $($migrations.Count) migrations, $($procs.Count) stored procedures." -ForegroundColor Green
