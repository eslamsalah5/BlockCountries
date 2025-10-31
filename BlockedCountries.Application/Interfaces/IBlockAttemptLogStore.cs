using BlockedCountries.Domain.Entities;

namespace BlockedCountries.Application.Interfaces;

public interface IBlockAttemptLogStore
{
    Task AddAsync(BlockAttemptLog log);
    Task<IEnumerable<BlockAttemptLog>> GetAllAsync(int page, int pageSize);
    Task<int> GetCountAsync();
}
