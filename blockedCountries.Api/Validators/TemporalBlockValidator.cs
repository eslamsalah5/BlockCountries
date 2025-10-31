using blockedCountries.Api.Endpoints.Countries;
using FastEndpoints;
using FluentValidation;

namespace blockedCountries.Api.Validators;

public class TemporalBlockValidator : Validator<TemporalBlockRequest>
{
    public TemporalBlockValidator()
    {
        RuleFor(x => x.CountryCode)
            .NotEmpty()
            .WithMessage("Country code is required")
            .Length(2)
            .WithMessage("Country code must be a 2-character ISO code");

        RuleFor(x => x.DurationMinutes)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Duration must be at least 1 minute")
            .LessThanOrEqualTo(1440)
            .WithMessage("Duration must not exceed 1440 minutes (24 hours)");
    }
}
