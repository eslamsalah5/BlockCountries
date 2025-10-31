using blockedCountries.Api.Validators;
using blockedCountries.Api.Endpoints.Countries;
using FluentAssertions;

namespace BlockedCountries.Tests.Validators;

public class BlockCountryValidatorTests
{
    [Theory]
    [InlineData("US")]
    [InlineData("EG")]
    [InlineData("GB")]
    public void Validate_ShouldAccept_ValidCountryCode(string code)
    {
        var validator = new BlockCountryValidator();
        var request = new BlockCountryRequest(code, "Test");

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("A")]
    [InlineData("ABC")]
    public void Validate_ShouldReject_InvalidCountryCode(string code)
    {
        var validator = new BlockCountryValidator();
        var request = new BlockCountryRequest(code, "Test");

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
    }
}
