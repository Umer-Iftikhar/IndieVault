using IndieVault.Data;
using IndieVault.Models;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Write.Implementations
{
    // Same EF Core logic as the old generic Repository<T>, just relocated here and trimmed to
    // create/update/delete: reads now go through Repositories/Read instead.
    public class WriteRepository<T> : IWriteRepository<T> where T : BaseEntity
    {
        protected readonly AppDbContext _context;

        public WriteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<T> CreateAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _context.Set<T>().AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public virtual async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Set<T>().FindAsync(new object?[] { id }, cancellationToken);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Entity of type {typeof(T).Name} with id {id} not found.");
            }
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
