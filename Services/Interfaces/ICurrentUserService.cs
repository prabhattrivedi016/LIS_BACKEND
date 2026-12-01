namespace LisBackend.Services.Interfaces;

/// <summary>
/// The logged-in user of the current request, read from the access token (JWT from api/User/login).
/// Every write passes <see cref="UserName"/> as createdBy / lastModifiedBy (VARCHAR(50) columns).
/// All values are null when the request carries no valid token.
/// </summary>
public interface ICurrentUserService
{
    int? UserId { get; }
    string? UserName { get; }
    /// <summary>The branch (center) the user logged in to.</summary>
    int? CenterId { get; }
    Guid? SessionId { get; }
}
