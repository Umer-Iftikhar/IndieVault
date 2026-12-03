using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Implementations
{
    // Composes the Dapper-backed read repository and the EF Core write repository behind the
    // original, unchanged IPlatformRepository contract, so nothing above this layer (DI registration
    // aside) needs to know the read and write sides now live in different places.
    public class PlatformRepository : IPlatformRepository
    {
        private readonly IPlatformReadRepository _read;
        private readonly IPlatformWriteRepository _write;

        public PlatformRepository(IPlatformReadRepository read, IPlatformWriteRepository write)
        {
            _read = read;
            _write = write;
        }

        public Task<Platform?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _read.GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => _read.ExistsAsync(id, cancellationToken);
        public Task<List<Platform>> GetAllAsync(CancellationToken cancellationToken = default) => _read.GetAllAsync(cancellationToken);
        public Task<Platform> CreateAsync(Platform entity, CancellationToken cancellationToken = default) => _write.CreateAsync(entity, cancellationToken);
        public Task UpdateAsync(Platform entity, CancellationToken cancellationToken = default) => _write.UpdateAsync(entity, cancellationToken);
        public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => _write.DeleteAsync(id, cancellationToken);
    }
}
