using IndieVault.Models;

namespace IndieVault.Repositories.Read.Interfaces
{
    public interface IDownloadReadRepository : IReadRepository<DownloadHistory>
    {
        Task<List<DownloadHistory>> GetDownloadHistoryByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    }
}
