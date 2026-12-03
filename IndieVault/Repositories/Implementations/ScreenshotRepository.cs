using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Implementations
{
    public class ScreenshotRepository : IScreenshotRepository
    {
        private readonly IScreenshotReadRepository _read;
        private readonly IScreenshotWriteRepository _write;

        public ScreenshotRepository(IScreenshotReadRepository read, IScreenshotWriteRepository write)
        {
            _read = read;
            _write = write;
        }

        public Task<Screenshot?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _read.GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => _read.ExistsAsync(id, cancellationToken);
        public Task<List<Screenshot>> GetAllAsync(CancellationToken cancellationToken = default) => _read.GetAllAsync(cancellationToken);
        public Task<Screenshot> CreateAsync(Screenshot entity, CancellationToken cancellationToken = default) => _write.CreateAsync(entity, cancellationToken);
        public Task UpdateAsync(Screenshot entity, CancellationToken cancellationToken = default) => _write.UpdateAsync(entity, cancellationToken);
        public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => _write.DeleteAsync(id, cancellationToken);

        public Task AddScreenshotsAsync(List<Screenshot> screenshots, CancellationToken cancellationToken = default) => _write.AddScreenshotsAsync(screenshots, cancellationToken);
        public Task<List<Screenshot>> GetScreenshotsByGameIdAsync(int gameId, CancellationToken cancellationToken = default) => _read.GetScreenshotsByGameIdAsync(gameId, cancellationToken);
        public Task DeleteScreenshotsByGameIdAsync(int gameId, CancellationToken cancellationToken = default) => _write.DeleteScreenshotsByGameIdAsync(gameId, cancellationToken);
    }
}
