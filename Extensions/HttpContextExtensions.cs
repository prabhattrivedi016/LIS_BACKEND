using System.Net;

namespace LisBackend.Extensions;

public static class HttpContextExtensions
{
    /// <summary>
    /// The client's IP address (Connection.RemoteIpAddress) as it should be stored:
    /// IPv4-mapped IPv6 ("::ffff:192.168.1.20") becomes plain IPv4 and the IPv6 loopback
    /// ("::1", a request from the same machine) becomes "127.0.0.1".
    /// Behind a reverse proxy, UseForwardedHeaders (Program.cs) has already replaced
    /// RemoteIpAddress with the client from X-Forwarded-For.
    /// </summary>
    public static string? GetClientIpAddress(this HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress;
        if (ip is null) return null;
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
        if (IPAddress.IPv6Loopback.Equals(ip)) ip = IPAddress.Loopback;
        return ip.ToString();
    }
}
