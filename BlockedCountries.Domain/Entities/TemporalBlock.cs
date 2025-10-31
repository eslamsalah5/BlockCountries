namespace BlockedCountries.Domain.Entities;

public class TemporalBlock
{
    public string CountryCode { get; init; }
    public string CountryName { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime ExpiresAt { get; init; }
    public int DurationMinutes { get; init; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    public TemporalBlock(string countryCode, string countryName, int durationMinutes)
    {
        CountryCode = countryCode?.ToUpperInvariant() ?? string.Empty;
        CountryName = countryName ?? countryCode ?? string.Empty;
        DurationMinutes = durationMinutes;
        CreatedAt = DateTime.UtcNow;
        ExpiresAt = CreatedAt.AddMinutes(durationMinutes);
    }
}
