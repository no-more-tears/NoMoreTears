using System.Net;
using Microsoft.AspNetCore.Http;

namespace NoMoreTears.Shared.Common.Utilities.Helpers;

/// <summary>
///     Helper class for retrieving the client's IP address from an HTTP request.
/// </summary>
public static class IpAddressHelper
{
    /// <summary>
    ///     Retrieves the client's IP address from the HTTP request.
    /// </summary>
    /// <remarks>
    ///     Only the connection address is used. Headers such as <c>X-Real-Ip</c> or <c>X-Forwarded-For</c> are set by the
    ///     client and can be forged; behind a reverse proxy the forwarded headers middleware replaces the connection
    ///     address with the forwarded one, and only for trusted proxies (<c>TrafficControl:KnownProxies</c>).
    /// </remarks>
    public static IPAddress? GetIpAddress(this HttpRequest httpRequest)
    {
        ArgumentNullException.ThrowIfNull(httpRequest);

        var ipAddress = httpRequest.HttpContext.Connection.RemoteIpAddress;

        return ipAddress is { IsIPv4MappedToIPv6: true }
            ? ipAddress.MapToIPv4()
            : ipAddress;
    }
}
