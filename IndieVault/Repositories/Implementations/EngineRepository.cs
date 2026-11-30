using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Implementations
{
    public class EngineRepository : IEngineRepository
    {
        private readonly IEngineReadRepository _read;
        private readonly IEngineWriteRepository _write;

        public EngineRepository(IEngineReadRepository read, IEngineWriteRepository write)
        {
            _read = read;
            _write = write;
        }

        public Task<Engine?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _read.GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => _read.ExistsAsync(id, cancellationToken);
        public Task<List<Engine>> GetAllAsync(CancellationToken cancellationToken = default) => _read.GetAllAsync(cancellationToken);
        public Task<Engine> CreateAsync(Engine entity, CancellationToken cancellationToken = default) => _write.CreateAsync(entity, cancellationToken);
        public Task UpdateAsync(Engine entity, CancellationToken cancellationToken = default) => _write.UpdateAsync(entity, cancellationToken);
        public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => _write.DeleteAsync(id, cancellationToken);

        public Task<Engine?> GetEngineByNameAsync(string name, CancellationToken cancellationToken = default) => _read.GetEngineByNameAsync(name, cancellationToken);
    }
}
