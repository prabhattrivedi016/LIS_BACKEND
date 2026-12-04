using LisBackend.Exceptions;
using LisBackend.Models.DTOs.DoctorMaster;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace LisBackend.Services;

public class DoctorMasterService : IDoctorMasterService
{
    // Same hashing as UserMasterService: ASP.NET Core's PasswordHasher (PBKDF2, random salt).
    // Never decrypted; check a login with _hasher.VerifyHashedPassword(_hashUser, hash, typedPassword).
    private static readonly PasswordHasher<object> _hasher = new();
    private static readonly object _hashUser = new();

    private readonly IDoctorMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public DoctorMasterService(IDoctorMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<DoctorMasterDto>> GetDoctorMasterAsync(DoctorMasterQueryDto query) =>
        _repository.GetDoctorMasterAsync(query);

    public async Task<DoctorSaveResultDto> CreateUpdateDoctorAsync(CreateUpdateDoctorMasterDto request)
    {
        request.DoctorName = request.DoctorName?.Trim();
        request.Email = BlankToNull(request.Email);
        request.Address = BlankToNull(request.Address);
        request.DoctorPhoto = BlankToNull(request.DoctorPhoto);
        request.DoctorSignature = BlankToNull(request.DoctorSignature);
        request.SendReportCopyVia = NormalizeIds(request.SendReportCopyVia);
        request.ActiveInCenters = NormalizeIds(request.ActiveInCenters);
        request.UserName = request.IsCreateLogin == 1 ? BlankToNull(request.UserName) : null;

        // empty password (or no login) = null hash = keep the current one on update
        var passwordHash = request.IsCreateLogin == 1 && !string.IsNullOrEmpty(request.Password)
            ? _hasher.HashPassword(_hashUser, request.Password)
            : null;

        // createdBy (new) / lastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateDoctorAsync(request, passwordHash, _currentUser.UserName);

        if (result.Result == DoctorSaveStatus.DuplicateUserName)
            throw new ConflictException($"User name '{request.UserName}' is already used.");

        if (result.Result == DoctorSaveStatus.DuplicateNameContact)
            throw new ConflictException(
                $"Doctor '{request.DoctorName}' with contact {request.Contact} already exists in this center.");

        return result;
    }

    // " 3, 1,1 " -> "1,3": sorted, no duplicates or spaces; nothing left = null
    private static string? NormalizeIds(string? ids)
    {
        var list = (ids ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .Distinct()
            .Order()
            .ToList();
        return list.Count == 0 ? null : string.Join(',', list);
    }

    private static string? BlankToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public Task<IEnumerable<DoctorMasterDto>> SearchDoctorsAsync(SearchDoctorMasterQueryDto query) =>
        _repository.SearchDoctorsAsync(query);
}
