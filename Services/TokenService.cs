using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using LisBackend.Models.Common;
using LisBackend.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace LisBackend.Services;

public class TokenService : ITokenService
{
    /// <summary>Claim names inside the access token (read back by CurrentUserService).</summary>
    public const string UserIdClaim = "userId";
    public const string UserNameClaim = "userName";
    public const string CenterIdClaim = "centerId";
    public const string SessionIdClaim = JwtRegisteredClaimNames.Sid;

    private readonly JwtSettings _settings;
    private readonly byte[] _key;

    public TokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;
        _key = Encoding.UTF8.GetBytes(_settings.Key);
    }

    public int RefreshTokenDays => _settings.RefreshTokenDays;

    public (string Token, DateTime ExpiresOnUtc, int ExpiresInSeconds) CreateAccessToken(
        int userId, string userName, int centerId, Guid sessionId)
    {
        var expires = DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            Expires = expires,
            Claims = new Dictionary<string, object>
            {
                // standard names (sub / unique_name) plus plain ones the app reads
                [JwtRegisteredClaimNames.Sub] = userId.ToString(),
                [JwtRegisteredClaimNames.UniqueName] = userName,
                [UserIdClaim] = userId.ToString(),
                [UserNameClaim] = userName,
                [CenterIdClaim] = centerId.ToString(),
                [SessionIdClaim] = sessionId.ToString(),
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
            },
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(_key), SecurityAlgorithms.HmacSha256)
        };

        var token = new JwtSecurityTokenHandler().CreateEncodedJwt(descriptor);
        return (token, expires, _settings.AccessTokenMinutes * 60);
    }

    public string CreateRefreshToken() =>
        Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));

    public string Hash(string value) =>
        Convert.ToBase64String(HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(value)));
}
