namespace BlockedCountries.Domain.Entities;

public class BlockRule
{
    public string CountryCode { get; init; }
    public string CountryName { get; init; }
    public DateTime CreatedAt { get; init; }

    public BlockRule(string countryCode, string countryName)
    {
        CountryCode = countryCode?.ToUpperInvariant() ?? string.Empty;
        CountryName = countryName ?? countryCode ?? string.Empty;
        CreatedAt = DateTime.UtcNow;
    }
}
