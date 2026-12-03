using IndieVault.Models;

namespace IndieVault.Repositories.Read.Interfaces
{
    public interface IGenreReadRepository : IReadRepository<Genre>
    {
        Task<Genre?> GetGenreByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}
