using IndieVault.Models;

namespace IndieVault.Repositories.Write.Interfaces
{
    // The write half of the old IRepository<T>. Still backed by EF Core, unchanged.
    public interface IWriteRepository<T> where T : BaseEntity
    {
        Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
