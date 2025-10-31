using System.Collections.Concurrent;
using BlockedCountries.Application.Interfaces;
using BlockedCountries.Domain.Entities;

namespace BlockedCountries.Infrastructure.Persistence;

public class InMemoryBlockedCountryStore : IBlockedCountryStore
{
    private readonly ConcurrentDictionary<string, BlockRule> _store = new();

    public Task<bool> AddAsync(BlockRule blockRule)
    {
        var added = _store.TryAdd(blockRule.CountryCode, blockRule);
        return Task.FromResult(added);
    }

    public Task<bool> RemoveAsync(string countryCode)
    {
        var removed = _store.TryRemove(countryCode.ToUpperInvariant(), out _);
        return Task.FromResult(removed);
    }

    public Task<BlockRule?> GetAsync(string countryCode)
    {
        _store.TryGetValue(countryCode.ToUpperInvariant(), out var rule);
        return Task.FromResult(rule);
    }

    public Task<IEnumerable<BlockRule>> GetAllAsync(int page, int pageSize, string? searchQuery)
    {
        var snapshot = _store.Values.ToList();
        
        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            var query = searchQuery.ToUpperInvariant();
            snapshot = snapshot
                .Where(r => r.CountryCode.Contains(query) || r.CountryName.ToUpperInvariant().Contains(query))
                .ToList();
        }

        var results = snapshot
            .OrderBy(r => r.CountryCode)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        return Task.FromResult<IEnumerable<BlockRule>>(results);
    }

    public Task<int> GetCountAsync(string? searchQuery)
    {
        var snapshot = _store.Values;
        
        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            var query = searchQuery.ToUpperInvariant();
            var count = snapshot.Count(r => r.CountryCode.Contains(query) || r.CountryName.ToUpperInvariant().Contains(query));
            return Task.FromResult(count);
        }

        return Task.FromResult(_store.Count);
    }

    public Task<bool> ExistsAsync(string countryCode)
    {
        var exists = _store.ContainsKey(countryCode.ToUpperInvariant());
        return Task.FromResult(exists);
    }
}
