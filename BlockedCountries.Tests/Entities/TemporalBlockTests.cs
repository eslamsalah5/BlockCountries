using BlockedCountries.Domain.Entities;
using FluentAssertions;

namespace BlockedCountries.Tests.Entities;

public class TemporalBlockTests
{
    [Fact]
    public void TemporalBlock_ShouldCreate_WithValidData()
    {
        var block = new TemporalBlock("US", "United States", 60);

        block.CountryCode.Should().Be("US");
        block.CountryName.Should().Be("United States");
        block.DurationMinutes.Should().Be(60);
    }

    [Fact]
    public void ExpiresAt_ShouldBe_CalculatedCorrectly()
    {
        var block = new TemporalBlock("EG", "Egypt", 30);
        var expected = block.CreatedAt.AddMinutes(30);

        block.ExpiresAt.Should().Be(expected);
    }

    [Fact]
    public void IsExpired_ShouldReturn_False_WhenNotExpired()
    {
        var block = new TemporalBlock("GB", "United Kingdom", 120);

        block.IsExpired.Should().BeFalse();
    }
}
