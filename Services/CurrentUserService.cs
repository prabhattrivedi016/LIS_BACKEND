using LisBackend.Services.Interfaces;

namespace LisBackend.Services;

/// <summary>Reads the claims TokenService puts in the access token.</summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _http;

    public CurrentUserService(IHttpContextAccessor http) => _http = http;

    private string? Claim(string type)
    {
        var user = _http.HttpContext?.User;
        return user?.Identity?.IsAuthenticated == true ? user.FindFirst(type)?.Value : null;
    }

    public int? UserId => int.TryParse(Claim(TokenService.UserIdClaim), out var id) ? id : null;

    public string? UserName => Claim(TokenService.UserNameClaim);

    public int? CenterId => int.TryParse(Claim(TokenService.CenterIdClaim), out var id) ? id : null;

    public Guid? SessionId => Guid.TryParse(Claim(TokenService.SessionIdClaim), out var id) ? id : null;
}
