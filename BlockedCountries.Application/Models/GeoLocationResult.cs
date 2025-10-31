namespace BlockedCountries.Application.Models;

public record GeoLocationResult(
    string Ip,
    string CountryCode,
    string CountryName,
    string? City = null,
    string? CurrencyCode = null,
    string? CurrencyName = null,
    string? CurrencySymbol = null
);
