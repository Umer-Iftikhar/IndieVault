using IndieVault.Models;

namespace IndieVault.Repositories.Read.Interfaces
{
    public interface IScreenshotReadRepository : IReadRepository<Screenshot>
    {
        Task<List<Screenshot>> GetScreenshotsByGameIdAsync(int gameId, CancellationToken cancellationToken = default);
    }
}
