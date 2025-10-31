namespace BlockedCountries.Domain.Entities;

public class Country
{
    public string Code { get; init; }
    public string Name { get; init; }

    public Country(string code, string name)
    {
        Code = code?.ToUpperInvariant() ?? string.Empty;
        Name = name ?? string.Empty;
    }
}
