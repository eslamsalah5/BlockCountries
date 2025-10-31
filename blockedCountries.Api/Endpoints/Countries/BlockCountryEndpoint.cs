using BlockedCountries.Application.Interfaces;
using BlockedCountries.Application.Models;
using BlockedCountries.Domain.Entities;
using FastEndpoints;

namespace blockedCountries.Api.Endpoints.Countries;

public record BlockCountryRequest(string CountryCode, string? CountryName = null);

public record BlockCountryResponse(string CountryCode, string CountryName, DateTime CreatedAt);

public class BlockCountryEndpoint : Endpoint<BlockCountryRequest, ApiResponse<BlockCountryResponse>>
{
    private readonly IBlockedCountryStore _store;
    private readonly IGeoIpService _geoIpService;

    public BlockCountryEndpoint(IBlockedCountryStore store, IGeoIpService geoIpService)
    {
        _store = store;
        _geoIpService = geoIpService;
    }

    public override void Configure()
    {
        Post("/api/countries/block");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Add a country to the blocked list";
            s.Description = "Permanently blocks a country by its ISO 2-letter code";
            s.Response<ApiResponse<BlockCountryResponse>>(200, "Country blocked or error details");
        });
    }

    public override async Task HandleAsync(BlockCountryRequest req, CancellationToken ct)
    {
        try
        {
            if (ValidationFailed)
            {
                var errors = ValidationFailures.Select(e => e.ErrorMessage).ToList();
                Response = ApiResponse<BlockCountryResponse>.ErrorResponse(errors);
                await HttpContext.Response.SendAsync(Response, 400, cancellation: ct);
                return;
            }

            var exists = await _store.ExistsAsync(req.CountryCode);
            if (exists)
            {
                Response = ApiResponse<BlockCountryResponse>.ErrorResponse("Country is already blocked");
                await HttpContext.Response.SendAsync(Response, 409, cancellation: ct);
                return;
            }

            var countryName = req.CountryName ?? req.CountryCode;
            var blockRule = new BlockRule(req.CountryCode, countryName);
            var added = await _store.AddAsync(blockRule);

            if (!added)
            {
                Response = ApiResponse<BlockCountryResponse>.ErrorResponse("Failed to add country to blocked list");
                await HttpContext.Response.SendAsync(Response, 500, cancellation: ct);
                return;
            }

            var responseData = new BlockCountryResponse(
                blockRule.CountryCode,
                blockRule.CountryName,
                blockRule.CreatedAt
            );

            Response = ApiResponse<BlockCountryResponse>.SuccessResponse(responseData, "Country blocked successfully");
            await HttpContext.Response.SendAsync(Response, 201, cancellation: ct);
        }
        catch (Exception ex)
        {
            Response = ApiResponse<BlockCountryResponse>.ErrorResponse($"An unexpected error occurred: {ex.Message}");
            await HttpContext.Response.SendAsync(Response, 500, cancellation: ct);
        }
    }
}

