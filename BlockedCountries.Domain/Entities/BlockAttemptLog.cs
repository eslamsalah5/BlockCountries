namespace BlockedCountries.Domain.Entities;

public class BlockAttemptLog
{
    public string IpAddress { get; init; }
    public string CountryCode { get; init; }
    public bool IsBlocked { get; init; }
    public DateTime Timestamp { get; init; }
    public string UserAgent { get; init; }

    public BlockAttemptLog(string ipAddress, string countryCode, bool isBlocked, string userAgent)
    {
        IpAddress = ipAddress ?? string.Empty;
        CountryCode = countryCode ?? "UNKNOWN";
        IsBlocked = isBlocked;
        UserAgent = userAgent ?? string.Empty;
        Timestamp = DateTime.UtcNow;
    }
}
