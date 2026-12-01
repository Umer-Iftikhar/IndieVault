using IndieVault.Models;

namespace IndieVault.Repositories.Interfaces
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<bool> ReviewExistsAsync(string userId, int gameId, CancellationToken cancellationToken = default);
        Task<int> CountReviewsAsync(CancellationToken cancellationToken = default);
    }
}
