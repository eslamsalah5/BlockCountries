using blockedCountries.Api.Validators;
using blockedCountries.Api.Endpoints.Countries;
using FluentAssertions;

namespace BlockedCountries.Tests.Validators;

public class TemporalBlockValidatorTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(60)]
    [InlineData(1440)]
    public void Validate_ShouldAccept_ValidDuration(int duration)
    {
        var validator = new TemporalBlockValidator();
        var request = new TemporalBlockRequest 
        { 
            CountryCode = "US", 
            CountryName = "Test", 
            DurationMinutes = duration 
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1441)]
    public void Validate_ShouldReject_InvalidDuration(int duration)
    {
        var validator = new TemporalBlockValidator();
        var request = new TemporalBlockRequest 
        { 
            CountryCode = "US", 
            CountryName = "Test", 
            DurationMinutes = duration 
        };

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
    }
}
