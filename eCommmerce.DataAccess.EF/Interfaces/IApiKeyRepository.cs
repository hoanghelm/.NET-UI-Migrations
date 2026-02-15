using eCommmerce.DataAccess.EF.Entities;

namespace eCommmerce.DataAccess.EF.Interfaces;

public interface IApiKeyRepository : IRepository<ApiKey>
{
    Task<ApiKey?> GetByKeyAsync(string key);
    Task<IEnumerable<ApiKey>> GetByUserIdAsync(Guid userId);
}
