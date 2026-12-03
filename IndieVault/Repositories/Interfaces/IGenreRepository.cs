using IndieVault.Models;

namespace IndieVault.Repositories.Interfaces
{
    public interface IGenreRepository : IRepository<Genre>
    {
        Task<bool> GenreExistsByNameAsync(string name, CancellationToken cancellationToken = default);
        Task<Genre?> GetGenreByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}
