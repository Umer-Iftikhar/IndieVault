using IndieVault.Models;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class GenreReadRepository : ReadRepositoryBase, IGenreReadRepository
    {
        public GenreReadRepository(IConfiguration configuration, ILogger<GenreReadRepository> logger)
            : base(configuration, logger)
        {
        }

        public async Task<Genre?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Genre>("sp_GetGenres", new { GenreId = (int?)id, Name = (string?)null }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<Genre>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<Genre>("sp_GetGenres", new { GenreId = (int?)null, Name = (string?)null }, cancellationToken);
        }

        // Also covers the old GenreExistsByNameAsync check: the caller checks the result for null.
        public async Task<Genre?> GetGenreByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Genre>("sp_GetGenres", new { GenreId = (int?)null, Name = name }, cancellationToken);
            return rows.FirstOrDefault();
        }
    }
}
