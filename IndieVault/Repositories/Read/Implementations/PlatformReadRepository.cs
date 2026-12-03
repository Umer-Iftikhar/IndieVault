using IndieVault.Models;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class PlatformReadRepository : ReadRepositoryBase, IPlatformReadRepository
    {
        public PlatformReadRepository(IConfiguration configuration, ILogger<PlatformReadRepository> logger)
            : base(configuration, logger)
        {
        }

        public async Task<Platform?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Platform>("sp_GetPlatforms", new { PlatformId = (int?)id }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<Platform>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<Platform>("sp_GetPlatforms", new { PlatformId = (int?)null }, cancellationToken);
        }
    }
}
