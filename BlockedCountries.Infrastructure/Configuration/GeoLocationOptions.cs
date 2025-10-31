namespace BlockedCountries.Infrastructure.Configuration;

public class GeoLocationOptions
{
    public string Provider { get; set; } = "ipgeolocation";
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.ipgeolocation.io";
    public int TimeoutMs { get; set; } = 5000;
    public int MaxRetries { get; set; } = 2;
}
