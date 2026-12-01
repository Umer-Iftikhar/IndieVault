using IndieVault.Models;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class EngineReadRepository : ReadRepositoryBase, IEngineReadRepository
    {
        public EngineReadRepository(IConfiguration configuration, ILogger<EngineReadRepository> logger)
            : base(configuration, logger)
        {
        }

        public async Task<Engine?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Engine>("sp_GetEngines", new { EngineId = (int?)id, Name = (string?)null }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<Engine>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<Engine>("sp_GetEngines", new { EngineId = (int?)null, Name = (string?)null }, cancellationToken);
        }

        // Also covers the old EngineExistsByNameAsync check: the caller checks the result for null.
        public async Task<Engine?> GetEngineByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Engine>("sp_GetEngines", new { EngineId = (int?)null, Name = name }, cancellationToken);
            return rows.FirstOrDefault();
        }
    }
}
