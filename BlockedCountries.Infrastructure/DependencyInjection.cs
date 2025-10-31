using BlockedCountries.Application.Interfaces;
using BlockedCountries.Infrastructure.Configuration;
using BlockedCountries.Infrastructure.Persistence;
using BlockedCountries.Infrastructure.Services;
using BlockedCountries.Infrastructure.BackgroundServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;

namespace BlockedCountries.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<GeoLocationOptions>(configuration.GetSection("GeoLocation"));

        services.AddSingleton<IBlockedCountryStore, InMemoryBlockedCountryStore>();
        services.AddSingleton<ITemporalBlockStore, InMemoryTemporalBlockStore>();
        services.AddSingleton<IBlockAttemptLogStore, InMemoryBlockAttemptLogStore>();

        services.AddHttpClient<IGeoIpService, IpApiGeoIpService>()
            .AddPolicyHandler(GetRetryPolicy());

        services.AddHostedService<TemporalBlockCleanupService>();

        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(2, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }
}
