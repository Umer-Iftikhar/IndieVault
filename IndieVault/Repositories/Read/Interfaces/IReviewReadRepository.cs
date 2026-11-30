using IndieVault.Models;

namespace IndieVault.Repositories.Read.Interfaces
{
    public interface IReviewReadRepository : IReadRepository<Review>
    {
        Task<bool> ReviewExistsAsync(string userId, int gameId, CancellationToken cancellationToken = default);
        Task<int> CountReviewsAsync(CancellationToken cancellationToken = default);
    }
}
