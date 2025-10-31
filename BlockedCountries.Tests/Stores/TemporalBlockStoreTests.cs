using BlockedCountries.Infrastructure.Persistence;
using BlockedCountries.Domain.Entities;
using FluentAssertions;

namespace BlockedCountries.Tests.Stores;

public class TemporalBlockStoreTests
{
    [Fact]
    public async Task AddAsync_ShouldAdd_NewBlock()
    {
        var store = new InMemoryTemporalBlockStore();

        var result = await store.AddAsync(new TemporalBlock("US", "United States", 60));

        result.Should().BeTrue();
    }

    [Fact]
    public async Task AddAsync_ShouldReturnFalse_WhenAlreadyExists()
    {
        var store = new InMemoryTemporalBlockStore();
        await store.AddAsync(new TemporalBlock("US", "United States", 60));

        var result = await store.AddAsync(new TemporalBlock("US", "United States", 120));

        result.Should().BeFalse();
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnTrue_WhenBlockExists()
    {
        var store = new InMemoryTemporalBlockStore();
        await store.AddAsync(new TemporalBlock("EG", "Egypt", 30));

        var exists = await store.ExistsAsync("EG");

        exists.Should().BeTrue();
    }
}
