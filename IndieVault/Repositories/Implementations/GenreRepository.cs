using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Implementations
{
    public class GenreRepository : IGenreRepository
    {
        private readonly IGenreReadRepository _read;
        private readonly IGenreWriteRepository _write;

        public GenreRepository(IGenreReadRepository read, IGenreWriteRepository write)
        {
            _read = read;
            _write = write;
        }

        public Task<Genre?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _read.GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => _read.ExistsAsync(id, cancellationToken);
        public Task<List<Genre>> GetAllAsync(CancellationToken cancellationToken = default) => _read.GetAllAsync(cancellationToken);
        public Task<Genre> CreateAsync(Genre entity, CancellationToken cancellationToken = default) => _write.CreateAsync(entity, cancellationToken);
        public Task UpdateAsync(Genre entity, CancellationToken cancellationToken = default) => _write.UpdateAsync(entity, cancellationToken);
        public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => _write.DeleteAsync(id, cancellationToken);

        public Task<Genre?> GetGenreByNameAsync(string name, CancellationToken cancellationToken = default) => _read.GetGenreByNameAsync(name, cancellationToken);

        public async Task<bool> GenreExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return (await _read.GetGenreByNameAsync(name, cancellationToken)) != null;
        }
    }
}
