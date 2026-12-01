using LisBackend.Exceptions;
using LisBackend.Models.DTOs.UserMaster;
using LisBackend.Models.Entities;
using LisBackend.Repositories.Interfaces;
using LisBackend.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace LisBackend.Services;

public class UserMasterService : IUserMasterService
{
    // ASP.NET Core's built-in hasher: PBKDF2 with a random salt per password.
    // Check a login later with _hasher.VerifyHashedPassword(user, user.PasswordHash, typedPassword).
    private static readonly PasswordHasher<UserMaster> _hasher = new();
    private static readonly UserMaster _hashUser = new();

    private readonly IUserMasterRepository _repository;
    private readonly ICurrentUserService _currentUser;

    public UserMasterService(IUserMasterRepository repository, ICurrentUserService currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<IEnumerable<UserMasterDto>> GetUserMasterAsync(UserMasterQueryDto query) =>
        _repository.GetUserMasterAsync(query);

    public Task<IEnumerable<UserMasterDto>> SearchUserMasterAsync(SearchUserMasterQueryDto query) =>
        _repository.SearchUserMasterAsync(query);

    public Task<bool> UpdateUserStatusAsync(UserStatusUpdateDto request, string? ipAddress)
    {
        // LastModifiedBy = the logged-in user from the access token
        return _repository.UpdateUserStatusAsync(
            request.UserId!.Value, request.IsActive == 1, _currentUser.UserName, ipAddress);
    }

    public async Task<UserSaveResultDto> CreateUpdateUserAsync(CreateUpdateUserMasterDto request, string? ipAddress)
    {
        // Trim text so " prabhat " and "prabhat" are the same username.
        request.Name = request.Name?.Trim();
        request.UserName = request.UserName?.Trim();
        request.Contact = BlankToNull(request.Contact);
        request.Email = BlankToNull(request.Email);
        request.Address = BlankToNull(request.Address);
        request.ActiveInCenters = NormalizeIds(request.ActiveInCenters);

        // Empty password on update = keep the current one (null hash).
        var passwordHash = Hash(request.Password);
        var profilePasswordHash = Hash(request.ProfilePassword);

        // CreatedBy (new) / LastModifiedBy (update) = the logged-in user from the access token
        var result = await _repository.CreateUpdateUserAsync(
            request, passwordHash, profilePasswordHash, _currentUser.UserName, ipAddress);

        if (result.Result == UserSaveStatus.DuplicateUserName)
            throw new ConflictException($"Username '{request.UserName}' is already used by another user.");

        return result;
    }

    private static string? Hash(string? password) =>
        string.IsNullOrEmpty(password) ? null : _hasher.HashPassword(_hashUser, password);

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
}
