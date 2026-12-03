using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Implementations
{
    // Composes the Dapper-backed read repository and the EF Core write repository behind the
    // original, unchanged ITagRepository contract, so nothing above this layer (DI registration
    // aside) needs to know the read and write sides now live in different places.
    public class TagRepository : ITagRepository
    {
        private readonly ITagReadRepository _read;
        private readonly ITagWriteRepository _write;

        public TagRepository(ITagReadRepository read, ITagWriteRepository write)
        {
            _read = read;
            _write = write;
        }

        public Task<Tag?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _read.GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => _read.ExistsAsync(id, cancellationToken);
        public Task<List<Tag>> GetAllAsync(CancellationToken cancellationToken = default) => _read.GetAllAsync(cancellationToken);
        public Task<Tag> CreateAsync(Tag entity, CancellationToken cancellationToken = default) => _write.CreateAsync(entity, cancellationToken);
        public Task UpdateAsync(Tag entity, CancellationToken cancellationToken = default) => _write.UpdateAsync(entity, cancellationToken);
        public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => _write.DeleteAsync(id, cancellationToken);
    }
}
