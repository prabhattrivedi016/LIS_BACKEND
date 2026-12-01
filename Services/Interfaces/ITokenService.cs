namespace LisBackend.Services.Interfaces;

/// <summary>Access tokens (JWT), refresh tokens and keyed hashes for secrets stored in the database.</summary>
public interface ITokenService
{
    /// <summary>
    /// Signed JWT with userId, userName, centerId (the login branch) and sid = sessionId
    /// (also sub / unique_name). ICurrentUserService reads them back on every request.
    /// </summary>
    (string Token, DateTime ExpiresOnUtc, int ExpiresInSeconds) CreateAccessToken(
        int userId, string userName, int centerId, Guid sessionId);

    /// <summary>Random, URL-safe refresh token (only its hash is stored).</summary>
    string CreateRefreshToken();

    /// <summary>HMAC-SHA256 (base64) keyed with the JWT key: what is stored instead of OTPs / refresh tokens.</summary>
    string Hash(string value);

    int RefreshTokenDays { get; }
}
