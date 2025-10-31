using BlockedCountries.Application.Models;

namespace BlockedCountries.Application.Interfaces;

public interface IGeoIpService
{
    Task<GeoLocationResult?> LookupAsync(string ipAddress);
}
