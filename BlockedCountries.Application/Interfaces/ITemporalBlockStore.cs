using BlockedCountries.Domain.Entities;

namespace BlockedCountries.Application.Interfaces;

public interface ITemporalBlockStore
{
    Task<bool> AddAsync(TemporalBlock temporalBlock);
    Task<bool> ExistsAsync(string countryCode);
    Task<TemporalBlock?> GetAsync(string countryCode);
    Task<int> RemoveExpiredAsync();
    Task<IEnumerable<TemporalBlock>> GetActiveAsync();
}
