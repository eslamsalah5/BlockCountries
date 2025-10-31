using BlockedCountries.Application.Interfaces;
using BlockedCountries.Application.Models;
using FastEndpoints;
using System.ComponentModel;

namespace blockedCountries.Api.Endpoints.Countries;

public class GetBlockedCountriesRequest
{
    [DefaultValue(1)]
    public int Page { get; set; } = 1;
    
    [DefaultValue(10)]
    public int PageSize { get; set; } = 10;
    
    public string? Q { get; set; }
}

public class BlockedCountryDto
{
    public string CountryCode { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class GetBlockedCountriesEndpoint : Endpoint<GetBlockedCountriesRequest, ApiResponse<PagedResult<BlockedCountryDto>>>
{
    private readonly IBlockedCountryStore _store;

    public GetBlockedCountriesEndpoint(IBlockedCountryStore store)
    {
        _store = store;
    }

    public override void Configure()
    {
        Get("/api/countries/blocked");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get all blocked countries";
            s.Description = "Returns a paginated list of blocked countries with optional search/filter";
            s.Response<ApiResponse<PagedResult<BlockedCountryDto>>>(200, "List of blocked countries or error");
        });
    }

    public override async Task HandleAsync(GetBlockedCountriesRequest req, CancellationToken ct)
    {
        try
        {
            if (ValidationFailed)
            {
                var errors = ValidationFailures.Select(e => e.ErrorMessage).ToList();
                Response = ApiResponse<PagedResult<BlockedCountryDto>>.ErrorResponse(errors);
                await HttpContext.Response.SendAsync(Response, 400, cancellation: ct);
                return;
            }

            var items = await _store.GetAllAsync(req.Page, req.PageSize, req.Q);
            var totalCount = await _store.GetCountAsync(req.Q);

            var dtos = items.Select(b => new BlockedCountryDto
            {
                CountryCode = b.CountryCode,
                CountryName = b.CountryName,
                CreatedAt = b.CreatedAt
            });

            var pagedResult = new PagedResult<BlockedCountryDto>(
                dtos,
                req.Page,
                req.PageSize,
                totalCount
            );

            Response = ApiResponse<PagedResult<BlockedCountryDto>>.SuccessResponse(pagedResult);
            await HttpContext.Response.SendAsync(Response, 200, cancellation: ct);
        }
        catch (Exception ex)
        {
            Response = ApiResponse<PagedResult<BlockedCountryDto>>.ErrorResponse($"An unexpected error occurred: {ex.Message}");
            await HttpContext.Response.SendAsync(Response, 500, cancellation: ct);
        }
    }
}
