using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Implementations
{
    public class DownloadRepository : IDownloadRepository
    {
        private readonly IDownloadReadRepository _read;
        private readonly IDownloadWriteRepository _write;

        public DownloadRepository(IDownloadReadRepository read, IDownloadWriteRepository write)
        {
            _read = read;
            _write = write;
        }

        public Task<DownloadHistory?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _read.GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => _read.ExistsAsync(id, cancellationToken);
        public Task<List<DownloadHistory>> GetAllAsync(CancellationToken cancellationToken = default) => _read.GetAllAsync(cancellationToken);
        public Task<DownloadHistory> CreateAsync(DownloadHistory entity, CancellationToken cancellationToken = default) => _write.CreateAsync(entity, cancellationToken);
        public Task UpdateAsync(DownloadHistory entity, CancellationToken cancellationToken = default) => _write.UpdateAsync(entity, cancellationToken);
        public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => _write.DeleteAsync(id, cancellationToken);

        public Task<List<DownloadHistory>> GetDownloadHistoryByUserIdAsync(string userId, CancellationToken cancellationToken = default) => _read.GetDownloadHistoryByUserIdAsync(userId, cancellationToken);
    }
}
