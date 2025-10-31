using BlockedCountries.Domain.Entities;

namespace BlockedCountries.Application.Interfaces;

public interface IBlockedCountryStore
{
    Task<bool> AddAsync(BlockRule blockRule);
    Task<bool> RemoveAsync(string countryCode);
    Task<BlockRule?> GetAsync(string countryCode);
    Task<IEnumerable<BlockRule>> GetAllAsync(int page, int pageSize, string? searchQuery);
    Task<int> GetCountAsync(string? searchQuery);
    Task<bool> ExistsAsync(string countryCode);
}
