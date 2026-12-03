using IndieVault.Models;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class TagReadRepository : ReadRepositoryBase, ITagReadRepository
    {
        public TagReadRepository(IConfiguration configuration, ILogger<TagReadRepository> logger)
            : base(configuration, logger)
        {
        }

        public async Task<Tag?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Tag>("sp_GetTags", new { TagId = (int?)id }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<Tag>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<Tag>("sp_GetTags", new { TagId = (int?)null }, cancellationToken);
        }
    }
}
