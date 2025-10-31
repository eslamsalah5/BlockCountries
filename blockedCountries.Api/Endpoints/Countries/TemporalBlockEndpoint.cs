using BlockedCountries.Application.Interfaces;
using BlockedCountries.Application.Models;
using BlockedCountries.Domain.Entities;
using FastEndpoints;

namespace blockedCountries.Api.Endpoints.Countries;

public class TemporalBlockRequest
{
    public string CountryCode { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string? CountryName { get; set; }
}

public class TemporalBlockResponse
{
    public string CountryCode { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}

public class TemporalBlockEndpoint : Endpoint<TemporalBlockRequest, ApiResponse<TemporalBlockResponse>>
{
    private readonly ITemporalBlockStore _temporalStore;
    private readonly IBlockedCountryStore _blockedStore;

    public TemporalBlockEndpoint(ITemporalBlockStore temporalStore, IBlockedCountryStore blockedStore)
    {
        _temporalStore = temporalStore;
        _blockedStore = blockedStore;
    }

    public override void Configure()
    {
        Post("/api/countries/temporal-block");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Temporarily block a country";
            s.Description = "Blocks a country for a specific duration (1-1440 minutes). Auto-removed after expiration.";
            s.Response<ApiResponse<TemporalBlockResponse>>(200, "Country temporarily blocked or error details");
        });
    }

    public override async Task HandleAsync(TemporalBlockRequest req, CancellationToken ct)
    {
        try
        {
            if (ValidationFailed)
            {
                var errors = ValidationFailures.Select(e => e.ErrorMessage).ToList();
                Response = ApiResponse<TemporalBlockResponse>.ErrorResponse(errors);
                await HttpContext.Response.SendAsync(Response, 400, cancellation: ct);
                return;
            }

            var isPermanentlyBlocked = await _blockedStore.ExistsAsync(req.CountryCode);
            if (isPermanentlyBlocked)
            {
                Response = ApiResponse<TemporalBlockResponse>.ErrorResponse("Country is already permanently blocked");
                await HttpContext.Response.SendAsync(Response, 409, cancellation: ct);
                return;
            }

            var isTemporarilyBlocked = await _temporalStore.ExistsAsync(req.CountryCode);
            if (isTemporarilyBlocked)
            {
                Response = ApiResponse<TemporalBlockResponse>.ErrorResponse("Country is already temporarily blocked");
                await HttpContext.Response.SendAsync(Response, 409, cancellation: ct);
                return;
            }

            var countryName = req.CountryName ?? req.CountryCode;
            
            var temporalBlock = new TemporalBlock(req.CountryCode, countryName, req.DurationMinutes);
            var added = await _temporalStore.AddAsync(temporalBlock);

            if (!added)
            {
                Response = ApiResponse<TemporalBlockResponse>.ErrorResponse("Failed to add temporal block");
                await HttpContext.Response.SendAsync(Response, 500, cancellation: ct);
                return;
            }

            var responseData = new TemporalBlockResponse
            {
                CountryCode = temporalBlock.CountryCode,
                CountryName = temporalBlock.CountryName,
                DurationMinutes = temporalBlock.DurationMinutes,
                CreatedAt = temporalBlock.CreatedAt,
                ExpiresAt = temporalBlock.ExpiresAt
            };

            Response = ApiResponse<TemporalBlockResponse>.SuccessResponse(responseData, "Country temporarily blocked successfully");
            await HttpContext.Response.SendAsync(Response, 201, cancellation: ct);
        }
        catch (Exception ex)
        {
            Response = ApiResponse<TemporalBlockResponse>.ErrorResponse($"An unexpected error occurred: {ex.Message}");
            await HttpContext.Response.SendAsync(Response, 500, cancellation: ct);
        }
    }
}
