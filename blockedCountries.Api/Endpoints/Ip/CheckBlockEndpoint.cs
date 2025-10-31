using BlockedCountries.Application.Interfaces;
using BlockedCountries.Application.Models;
using BlockedCountries.Domain.Entities;
using BlockedCountries.Infrastructure.Utilities;
using FastEndpoints;
using Microsoft.Extensions.Configuration;

namespace blockedCountries.Api.Endpoints.Ip;

public class CheckBlockResponse
{
    public bool Blocked { get; set; }
    public string Ip { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
}

public class CheckBlockEndpoint : EndpointWithoutRequest<ApiResponse<CheckBlockResponse>>
{
    private readonly IGeoIpService _geoIpService;
    private readonly IBlockedCountryStore _blockedStore;
    private readonly ITemporalBlockStore _temporalStore;
    private readonly IBlockAttemptLogStore _logStore;
    private readonly IConfiguration _configuration;

    public CheckBlockEndpoint(
        IGeoIpService geoIpService,
        IBlockedCountryStore blockedStore,
        ITemporalBlockStore temporalStore,
        IBlockAttemptLogStore logStore,
        IConfiguration configuration)
    {
        _geoIpService = geoIpService;
        _blockedStore = blockedStore;
        _temporalStore = temporalStore;
        _logStore = logStore;
        _configuration = configuration;
    }

    public override void Configure()
    {
        Get("/api/ip/check-block");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Verify if caller's IP is blocked";
            s.Description = "Fetches caller's IP, looks up country, checks if blocked, and logs the attempt";
            s.Response<ApiResponse<CheckBlockResponse>>(200, "Block status or error");
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        try
        {
            var useForwardedHeaders = _configuration.GetValue<bool>("UseForwardedHeaders");
            var clientIp = IpAddressValidator.ExtractClientIp(HttpContext, useForwardedHeaders);

            if (string.IsNullOrWhiteSpace(clientIp))
            {
                Response = ApiResponse<CheckBlockResponse>.ErrorResponse("Unable to determine client IP address");
                await HttpContext.Response.SendAsync(Response, 400, cancellation: ct);
                return;
            }

            var geoResult = await _geoIpService.LookupAsync(clientIp);

            if (geoResult == null)
            {
                Response = ApiResponse<CheckBlockResponse>.ErrorResponse("Failed to lookup IP location");
                await HttpContext.Response.SendAsync(Response, 500, cancellation: ct);
                return;
            }

            var isPermanentlyBlocked = await _blockedStore.ExistsAsync(geoResult.CountryCode);
            var isTemporarilyBlocked = await _temporalStore.ExistsAsync(geoResult.CountryCode);
            var isBlocked = isPermanentlyBlocked || isTemporarilyBlocked;

            var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();
            var log = new BlockAttemptLog(geoResult.Ip, geoResult.CountryCode, isBlocked, userAgent);
            await _logStore.AddAsync(log);

            var responseData = new CheckBlockResponse
            {
                Blocked = isBlocked,
                Ip = geoResult.Ip,
                CountryCode = geoResult.CountryCode,
                CountryName = geoResult.CountryName
            };

            Response = ApiResponse<CheckBlockResponse>.SuccessResponse(responseData);
            await HttpContext.Response.SendAsync(Response, 200, cancellation: ct);
        }
        catch (Exception ex)
        {
            Response = ApiResponse<CheckBlockResponse>.ErrorResponse($"An unexpected error occurred: {ex.Message}");
            await HttpContext.Response.SendAsync(Response, 500, cancellation: ct);
        }
    }
}
