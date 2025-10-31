using System.Collections.Concurrent;
using BlockedCountries.Application.Interfaces;
using BlockedCountries.Domain.Entities;

namespace BlockedCountries.Infrastructure.Persistence;

public class InMemoryTemporalBlockStore : ITemporalBlockStore
{
    private readonly ConcurrentDictionary<string, TemporalBlock> _store = new();

    public Task<bool> AddAsync(TemporalBlock temporalBlock)
    {
        var added = _store.TryAdd(temporalBlock.CountryCode, temporalBlock);
        return Task.FromResult(added);
    }

    public Task<bool> ExistsAsync(string countryCode)
    {
        if (_store.TryGetValue(countryCode.ToUpperInvariant(), out var block))
        {
            if (block.IsExpired)
            {
                _store.TryRemove(countryCode.ToUpperInvariant(), out _);
                return Task.FromResult(false);
            }
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public Task<TemporalBlock?> GetAsync(string countryCode)
    {
        if (_store.TryGetValue(countryCode.ToUpperInvariant(), out var block))
        {
            if (block.IsExpired)
            {
                _store.TryRemove(countryCode.ToUpperInvariant(), out _);
                return Task.FromResult<TemporalBlock?>(null);
            }
            return Task.FromResult<TemporalBlock?>(block);
        }
        return Task.FromResult<TemporalBlock?>(null);
    }

    public Task<int> RemoveExpiredAsync()
    {
        var expired = _store.Values.Where(b => b.IsExpired).ToList();
        var removed = 0;

        foreach (var block in expired)
        {
            if (_store.TryRemove(block.CountryCode, out _))
                removed++;
        }

        return Task.FromResult(removed);
    }

    public Task<IEnumerable<TemporalBlock>> GetActiveAsync()
    {
        var active = _store.Values.Where(b => !b.IsExpired).ToList();
        return Task.FromResult<IEnumerable<TemporalBlock>>(active);
    }
}
