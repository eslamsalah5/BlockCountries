using blockedCountries.Api.Endpoints.Countries;
using FastEndpoints;
using FluentValidation;

namespace blockedCountries.Api.Validators;

public class BlockCountryValidator : Validator<BlockCountryRequest>
{
    public BlockCountryValidator()
    {
        RuleFor(x => x.CountryCode)
            .NotEmpty()
            .WithMessage("Country code is required")
            .Length(2)
            .WithMessage("Country code must be a 2-character ISO code");
    }
}
