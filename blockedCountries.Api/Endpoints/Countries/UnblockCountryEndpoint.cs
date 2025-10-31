using BlockedCountries.Application.Interfaces;
using BlockedCountries.Application.Models;
using FastEndpoints;

namespace blockedCountries.Api.Endpoints.Countries;

public class UnblockCountryEndpoint : EndpointWithoutRequest<ApiResponse<object>>
{
    private readonly IBlockedCountryStore _store;

    public UnblockCountryEndpoint(IBlockedCountryStore store)
    {
        _store = store;
    }

    public override void Configure()
    {
        Delete("/api/countries/block/{countryCode}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Remove a country from the blocked list";
            s.Description = "Unblocks a country by its ISO 2-letter code";
            s.Response<ApiResponse<object>>(200, "Country unblocked or error details");
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        try
        {
            var countryCode = Route<string>("countryCode");

            if (string.IsNullOrWhiteSpace(countryCode))
            {
                Response = ApiResponse<object>.ErrorResponse("Country code is required");
                await HttpContext.Response.SendAsync(Response, 400, cancellation: ct);
                return;
            }

            var removed = await _store.RemoveAsync(countryCode);

            if (!removed)
            {
                Response = ApiResponse<object>.ErrorResponse("Country not found in blocked list");
                await HttpContext.Response.SendAsync(Response, 404, cancellation: ct);
                return;
            }

            Response = ApiResponse<object>.SuccessResponse(new { countryCode }, "Country unblocked successfully");
            await HttpContext.Response.SendAsync(Response, 200, cancellation: ct);
        }
        catch (Exception ex)
        {
            Response = ApiResponse<object>.ErrorResponse($"An unexpected error occurred: {ex.Message}");
            await HttpContext.Response.SendAsync(Response, 500, cancellation: ct);
        }
    }
}
