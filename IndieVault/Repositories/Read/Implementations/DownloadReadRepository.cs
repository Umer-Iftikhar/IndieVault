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

        // Flat row shape sp_GetDownloadHistories returns: the download's own columns plus the game title,
        // since Dapper cannot populate nested navigation properties from a flat result set.
        private class DownloadHistoryRow
        {
            public int Id { get; set; }
            public DateTime DownloadDate { get; set; }
            public int GameId { get; set; }
            public string UserId { get; set; } = string.Empty;
            public string? GameTitle { get; set; }
        }

        private static DownloadHistory ToDownloadHistory(DownloadHistoryRow row)
        {
            return new DownloadHistory
            {
                Id = row.Id,
                DownloadDate = row.DownloadDate,
                GameId = row.GameId,
                UserId = row.UserId,
                Game = new Game { Id = row.GameId, Title = row.GameTitle ?? string.Empty }
            };
        }

        private async Task<List<DownloadHistory>> QueryDownloadsAsync(int? downloadHistoryId, string? userId, CancellationToken cancellationToken)
        {
            var rows = await QueryListAsync<DownloadHistoryRow>("sp_GetDownloadHistories",
                new { DownloadHistoryId = downloadHistoryId, UserId = userId }, cancellationToken);
            return rows.Select(ToDownloadHistory).ToList();
        }

        public async Task<DownloadHistory?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await QueryDownloadsAsync(id, null, cancellationToken)).FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<DownloadHistory>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryDownloadsAsync(null, null, cancellationToken);
        }

        public async Task<List<DownloadHistory>> GetDownloadHistoryByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await QueryDownloadsAsync(null, userId, cancellationToken);
        }
    }
}
