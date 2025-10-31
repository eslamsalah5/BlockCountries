using System.Text.Json;
using System.Text.Json.Serialization;
using BlockedCountries.Application.Interfaces;
using BlockedCountries.Application.Models;
using BlockedCountries.Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace BlockedCountries.Infrastructure.Services;

public class IpApiGeoIpService : IGeoIpService
{
    private readonly HttpClient _httpClient;
    private readonly GeoLocationOptions _options;

    public IpApiGeoIpService(HttpClient httpClient, IOptions<GeoLocationOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _httpClient.Timeout = TimeSpan.FromMilliseconds(_options.TimeoutMs);
    }

    public async Task<GeoLocationResult?> LookupAsync(string ipAddress)
    {
        try
        {
            var url = $"{_options.BaseUrl}/v2/ipgeo?apiKey={_options.ApiKey}";
            
            if (!string.IsNullOrWhiteSpace(ipAddress) && !IsLocalhost(ipAddress))
                url += $"&ip={ipAddress}";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var content = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<ApiResponse>(content);

            if (data?.Location == null || string.IsNullOrWhiteSpace(data.Location.CountryCode))
                return null;

            return new GeoLocationResult(
                data.Ip ?? ipAddress,
                data.Location.CountryCode,
                data.Location.CountryName ?? data.Location.CountryCode,
                data.Location.City,
                data.Currency?.Code,
                data.Currency?.Name,
                data.Currency?.Symbol
            );
        }
        catch
        {
            return null;
        }
    }

    private static bool IsLocalhost(string ipAddress)
    {
        return ipAddress == "::1" || ipAddress == "127.0.0.1" || ipAddress.StartsWith("::ffff:127.0.0.1");
    }

    private record ApiResponse(
        [property: JsonPropertyName("ip")] string? Ip,
        [property: JsonPropertyName("location")] LocationData? Location,
        [property: JsonPropertyName("currency")] CurrencyData? Currency
    );

    private record LocationData(
        [property: JsonPropertyName("country_code2")] string? CountryCode,
        [property: JsonPropertyName("country_name")] string? CountryName,
        [property: JsonPropertyName("city")] string? City
    );
    
    private record CurrencyData(
        [property: JsonPropertyName("code")] string? Code,
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("symbol")] string? Symbol
    );
}
