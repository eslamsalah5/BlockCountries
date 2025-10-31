using BlockedCountries.Infrastructure.Persistence;
using BlockedCountries.Domain.Entities;
using FluentAssertions;

namespace BlockedCountries.Tests.Stores;

public class BlockedCountryStoreTests
{
    [Fact]
    public async Task AddAsync_ShouldAdd_NewCountry()
    {
        var store = new InMemoryBlockedCountryStore();

        var result = await store.AddAsync(new BlockRule("US", "United States"));

        result.Should().BeTrue();
    }

    [Fact]
    public async Task AddAsync_ShouldReturnFalse_WhenAlreadyExists()
    {
        var store = new InMemoryBlockedCountryStore();
        await store.AddAsync(new BlockRule("US", "United States"));

        var result = await store.AddAsync(new BlockRule("US", "United States"));

        result.Should().BeFalse();
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnTrue_WhenCountryExists()
    {
        var store = new InMemoryBlockedCountryStore();
        await store.AddAsync(new BlockRule("EG", "Egypt"));

        var exists = await store.ExistsAsync("EG");

        exists.Should().BeTrue();
    }

    [Fact]
    public async Task RemoveAsync_ShouldRemove_ExistingCountry()
    {
        var store = new InMemoryBlockedCountryStore();
        await store.AddAsync(new BlockRule("GB", "United Kingdom"));

        var result = await store.RemoveAsync("GB");

        result.Should().BeTrue();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturn_AllCountries()
    {
        var store = new InMemoryBlockedCountryStore();
        await store.AddAsync(new BlockRule("US", "United States"));
        await store.AddAsync(new BlockRule("EG", "Egypt"));

        var countries = await store.GetAllAsync(1, 10, null);

        countries.Count().Should().Be(2);
    }
}
