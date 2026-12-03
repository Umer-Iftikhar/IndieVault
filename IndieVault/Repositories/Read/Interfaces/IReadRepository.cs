using IndieVault.Models;

namespace IndieVault.Repositories.Read.Interfaces
{
    // The read half of the old IRepository<T>. Backed by Dapper and a stored procedure, not EF Core.
    public interface IReadRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
        Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
