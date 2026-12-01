using IndieVault.Models;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class ScreenshotReadRepository : ReadRepositoryBase, IScreenshotReadRepository
    {
        public ScreenshotReadRepository(IConfiguration configuration, ILogger<ScreenshotReadRepository> logger)
            : base(configuration, logger)
        {
        }

        public async Task<Screenshot?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Screenshot>("sp_GetScreenshots",
                new { ScreenshotId = (int?)id, GameId = (int?)null }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<Screenshot>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<Screenshot>("sp_GetScreenshots",
                new { ScreenshotId = (int?)null, GameId = (int?)null }, cancellationToken);
        }

        public async Task<List<Screenshot>> GetScreenshotsByGameIdAsync(int gameId, CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<Screenshot>("sp_GetScreenshots",
                new { ScreenshotId = (int?)null, GameId = (int?)gameId }, cancellationToken);
        }
    }
}
