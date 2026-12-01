namespace LisBackend.Models.Entities;

/// <summary>Maps to dbo.LoginHistoryMaster: one row per login session.</summary>
public class LoginHistoryMaster
{
    public int LoginHistoryId { get; set; }
    public Guid SessionId { get; set; }
    public int UserId { get; set; }
    public int CenterId { get; set; }
    public DateTime LoginOn { get; set; }
    public DateTime? LogoutOn { get; set; }
    /// <summary>Manual / Forced.</summary>
    public string? LogoutType { get; set; }
    /// <summary>1 = session live, 0 = logged out.</summary>
    public int IsActive { get; set; }
    public string? RefreshTokenHash { get; set; }
    public DateTime? RefreshTokenExpiresOn { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Location { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}

/// <summary>Maps to dbo.LoginOtpMaster: login OTPs (hash only).</summary>
public class LoginOtpMaster
{
    public int LoginOtpId { get; set; }
    public int UserId { get; set; }
    public int CenterId { get; set; }
    public string? Contact { get; set; }
    public string? OtpHash { get; set; }
    public DateTime ExpiresOn { get; set; }
    public int AttemptCount { get; set; }
    public int IsUsed { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public Guid UniqueId { get; set; }
}
