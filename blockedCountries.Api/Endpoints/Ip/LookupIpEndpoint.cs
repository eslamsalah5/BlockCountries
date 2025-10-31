using BlockedCountries.Application.Interfaces;
using BlockedCountries.Application.Models;
using BlockedCountries.Infrastructure.Utilities;
using FastEndpoints;
using Microsoft.Extensions.Configuration;

namespace blockedCountries.Api.Endpoints.Ip;

public class LookupIpRequest
{
    public string? IpAddress { get; set; }
}

public class LookupIpResponse
{
    public string Ip { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public string? City { get; set; }
    public string? CurrencyCode { get; set; }
    public string? CurrencyName { get; set; }
    public string? CurrencySymbol { get; set; }
}

public class LookupIpEndpoint : Endpoint<LookupIpRequest, ApiResponse<LookupIpResponse>>
{
    private readonly IGeoIpService _geoIpService;
    private readonly IConfiguration _configuration;

    public LookupIpEndpoint(IGeoIpService geoIpService, IConfiguration configuration)
    {
        _geoIpService = geoIpService;
        _configuration = configuration;
    }

    public override void Configure()
    {
        Get("/api/ip/lookup");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Find country via IP lookup";
            s.Description = "Calls third-party API to fetch country details. If ipAddress is omitted, uses caller's IP";
            s.Response<ApiResponse<LookupIpResponse>>(200, "Country details or error");
        });
    }

    public override async Task HandleAsync(LookupIpRequest req, CancellationToken ct)
    {
        try
        {
            if (ValidationFailed)
            {
                var errors = ValidationFailures.Select(e => e.ErrorMessage).ToList();
                Response = ApiResponse<LookupIpResponse>.ErrorResponse(errors);
                await HttpContext.Response.SendAsync(Response, 400, cancellation: ct);
                return;
            }

            var ipToLookup = req.IpAddress;

            if (string.IsNullOrWhiteSpace(ipToLookup))
            {
                var useForwardedHeaders = _configuration.GetValue<bool>("UseForwardedHeaders");
                ipToLookup = IpAddressValidator.ExtractClientIp(HttpContext, useForwardedHeaders);
            }

            if (string.IsNullOrWhiteSpace(ipToLookup))
            {
                Response = ApiResponse<LookupIpResponse>.ErrorResponse("Unable to determine IP address");
                await HttpContext.Response.SendAsync(Response, 400, cancellation: ct);
                return;
            }

            var result = await _geoIpService.LookupAsync(ipToLookup);

            if (result == null)
            {
                Response = ApiResponse<LookupIpResponse>.ErrorResponse("Failed to lookup IP address");
                await HttpContext.Response.SendAsync(Response, 500, cancellation: ct);
                return;
            }

            var responseData = new LookupIpResponse
            {
                Ip = result.Ip,
                CountryCode = result.CountryCode,
                CountryName = result.CountryName,
                City = result.City,
                CurrencyCode = result.CurrencyCode,
                CurrencyName = result.CurrencyName,
                CurrencySymbol = result.CurrencySymbol
            };

            Response = ApiResponse<LookupIpResponse>.SuccessResponse(responseData);
            await HttpContext.Response.SendAsync(Response, 200, cancellation: ct);
        }
        catch (Exception ex)
        {
            Response = ApiResponse<LookupIpResponse>.ErrorResponse($"An unexpected error occurred: {ex.Message}");
            await HttpContext.Response.SendAsync(Response, 500, cancellation: ct);
        }
    }
}
