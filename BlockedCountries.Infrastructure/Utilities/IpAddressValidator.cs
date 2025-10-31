using System.Net;

namespace BlockedCountries.Infrastructure.Utilities;

public static class IpAddressValidator
{
    public static bool IsValid(string ipAddress)
    {
        return IPAddress.TryParse(ipAddress, out _);
    }

    public static string? ExtractClientIp(Microsoft.AspNetCore.Http.HttpContext context, bool useForwardedHeaders)
    {
        if (useForwardedHeaders)
        {
            var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(forwardedFor))
            {
                var ips = forwardedFor.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (ips.Length > 0 && IsValid(ips[0].Trim()))
                    return ips[0].Trim();
            }

            var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(realIp) && IsValid(realIp))
                return realIp;
        }

        return context.Connection.RemoteIpAddress?.ToString();
    }
}
