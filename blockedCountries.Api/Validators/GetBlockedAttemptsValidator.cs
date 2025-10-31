using blockedCountries.Api.Endpoints.Logs;
using FastEndpoints;
using FluentValidation;

namespace blockedCountries.Api.Validators;

public class GetBlockedAttemptsValidator : Validator<GetBlockedAttemptsRequest>
{
    public GetBlockedAttemptsValidator()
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
