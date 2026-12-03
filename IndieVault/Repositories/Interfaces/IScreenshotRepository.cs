using IndieVault.Models;

namespace IndieVault.Repositories.Interfaces
{
    public interface IScreenshotRepository : IRepository<Screenshot>
    {
        Task AddScreenshotsAsync(List<Screenshot> screenshots, CancellationToken cancellationToken = default);
        Task<List<Screenshot>> GetScreenshotsByGameIdAsync(int gameId, CancellationToken cancellationToken = default);
        Task DeleteScreenshotsByGameIdAsync(int gameId, CancellationToken cancellationToken = default);
    }
}
