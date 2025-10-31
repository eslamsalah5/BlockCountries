using BlockedCountries.Infrastructure.Persistence;
using BlockedCountries.Domain.Entities;
using FluentAssertions;

namespace BlockedCountries.Tests.Stores;

public class BlockAttemptLogStoreTests
{
    [Fact]
    public async Task AddAsync_ShouldAdd_NewLog()
    {
        var store = new InMemoryBlockAttemptLogStore();
        var log = new BlockAttemptLog("8.8.8.8", "US", true, "TestAgent");

        await store.AddAsync(log);

        var logs = await store.GetAllAsync(1, 10);
        logs.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturn_AllLogs()
    {
        var store = new InMemoryBlockAttemptLogStore();
        await store.AddAsync(new BlockAttemptLog("1.1.1.1", "US", true, "Agent1"));
        await store.AddAsync(new BlockAttemptLog("2.2.2.2", "EG", false, "Agent2"));

        var logs = await store.GetAllAsync(1, 10);

        logs.Count().Should().Be(2);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturn_Empty_WhenNoLogs()
    {
        var store = new InMemoryBlockAttemptLogStore();

        var logs = await store.GetAllAsync(1, 10);

        logs.Should().BeEmpty();
    }
}
