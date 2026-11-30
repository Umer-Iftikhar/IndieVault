using IndieVault.Models;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class DownloadReadRepository : ReadRepositoryBase, IDownloadReadRepository
    {
        public DownloadReadRepository(IConfiguration configuration, ILogger<DownloadReadRepository> logger)
            : base(configuration, logger)
        {
        }

        public async Task<DownloadHistory?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<DownloadHistory>("sp_GetDownloadHistories",
                new { DownloadHistoryId = (int?)id, UserId = (string?)null }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<DownloadHistory>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<DownloadHistory>("sp_GetDownloadHistories",
                new { DownloadHistoryId = (int?)null, UserId = (string?)null }, cancellationToken);
        }

        public async Task<List<DownloadHistory>> GetDownloadHistoryByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<DownloadHistory>("sp_GetDownloadHistories",
                new { DownloadHistoryId = (int?)null, UserId = userId }, cancellationToken);
        }
    }
}
