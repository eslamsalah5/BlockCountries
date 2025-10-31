using blockedCountries.Api.Endpoints.Ip;
using FastEndpoints;
using FluentValidation;
using System.Net;

namespace blockedCountries.Api.Validators;

public class LookupIpValidator : Validator<LookupIpRequest>
{
    public LookupIpValidator()
    {
        RuleFor(x => x.IpAddress)
            .Must(BeValidIpAddress)
            .When(x => !string.IsNullOrWhiteSpace(x.IpAddress))
            .WithMessage("Invalid IP address format");
    }

    private bool BeValidIpAddress(string? ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
            return true;

        return IPAddress.TryParse(ipAddress, out _);
    }
}
