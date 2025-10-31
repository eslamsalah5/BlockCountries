using System.Collections.Concurrent;
using BlockedCountries.Application.Interfaces;
using BlockedCountries.Domain.Entities;

namespace BlockedCountries.Infrastructure.Persistence;

public class InMemoryBlockAttemptLogStore : IBlockAttemptLogStore
{
    private readonly ConcurrentQueue<BlockAttemptLog> _logs = new();

    public Task AddAsync(BlockAttemptLog log)
    {
        _logs.Enqueue(log);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<BlockAttemptLog>> GetAllAsync(int page, int pageSize)
    {
        var snapshot = _logs.ToList();
        var results = snapshot
            .OrderByDescending(l => l.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        return Task.FromResult<IEnumerable<BlockAttemptLog>>(results);
    }

    public Task<int> GetCountAsync()
    {
        return Task.FromResult(_logs.Count);
    }
}
