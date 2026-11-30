using IndieVault.Models;

namespace IndieVault.Repositories.Write.Interfaces
{
    public interface IScreenshotWriteRepository : IWriteRepository<Screenshot>
    {
        Task AddScreenshotsAsync(List<Screenshot> screenshots, CancellationToken cancellationToken = default);
        Task DeleteScreenshotsByGameIdAsync(int gameId, CancellationToken cancellationToken = default);
    }
}
