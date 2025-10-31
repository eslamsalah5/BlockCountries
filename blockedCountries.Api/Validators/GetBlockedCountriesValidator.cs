using blockedCountries.Api.Endpoints.Countries;
using FastEndpoints;
using FluentValidation;

namespace blockedCountries.Api.Validators;

public class GetBlockedCountriesValidator : Validator<GetBlockedCountriesRequest>
{
    public GetBlockedCountriesValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .WithMessage("Page size must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("Page size must not exceed 100");
    }
}
