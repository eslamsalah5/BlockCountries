using BlockedCountries.Domain.Entities;
using FluentAssertions;

namespace BlockedCountries.Tests.Entities;

public class BlockRuleTests
{
    [Fact]
    public void BlockRule_ShouldCreate_WithValidData()
    {
        var country = new BlockRule("US", "United States");

        country.CountryCode.Should().Be("US");
        country.CountryName.Should().Be("United States");
    }

    [Fact]
    public void CreatedAt_ShouldBe_UtcTime()
    {
        var country = new BlockRule("EG", "Egypt");

        country.CreatedAt.Kind.Should().Be(DateTimeKind.Utc);
    }
}
