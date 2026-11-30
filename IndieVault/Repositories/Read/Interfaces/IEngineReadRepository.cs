using IndieVault.Models;

namespace IndieVault.Repositories.Read.Interfaces
{
    public interface IEngineReadRepository : IReadRepository<Engine>
    {
        Task<Engine?> GetEngineByNameAsync(string name, CancellationToken cancellationToken = default);
    }
}
