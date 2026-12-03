using IndieVault.Models;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class ReviewReadRepository : ReadRepositoryBase, IReviewReadRepository
    {
        public ReviewReadRepository(IConfiguration configuration, ILogger<ReviewReadRepository> logger)
            : base(configuration, logger)
        {
        }

        public async Task<Review?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Review>("sp_GetReviews",
                new { ReviewId = (int?)id, GameId = (int?)null, UserId = (string?)null }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<Review>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<Review>("sp_GetReviews",
                new { ReviewId = (int?)null, GameId = (int?)null, UserId = (string?)null }, cancellationToken);
        }

        public async Task<bool> ReviewExistsAsync(string userId, int gameId, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Review>("sp_GetReviews",
                new { ReviewId = (int?)null, GameId = (int?)gameId, UserId = userId }, cancellationToken);
            return rows.Count > 0;
        }

        public async Task<int> CountReviewsAsync(CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<int>("sp_GetReviewCount", new { GameId = (int?)null }, cancellationToken);
            return rows.FirstOrDefault();
        }
    }
}
