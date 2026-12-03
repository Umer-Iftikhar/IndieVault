using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Implementations
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly IReviewReadRepository _read;
        private readonly IReviewWriteRepository _write;

        public ReviewRepository(IReviewReadRepository read, IReviewWriteRepository write)
        {
            _read = read;
            _write = write;
        }

        public Task<Review?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _read.GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => _read.ExistsAsync(id, cancellationToken);
        public Task<List<Review>> GetAllAsync(CancellationToken cancellationToken = default) => _read.GetAllAsync(cancellationToken);
        public Task<Review> CreateAsync(Review entity, CancellationToken cancellationToken = default) => _write.CreateAsync(entity, cancellationToken);
        public Task UpdateAsync(Review entity, CancellationToken cancellationToken = default) => _write.UpdateAsync(entity, cancellationToken);
        public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => _write.DeleteAsync(id, cancellationToken);

        public Task<bool> ReviewExistsAsync(string userId, int gameId, CancellationToken cancellationToken = default) => _read.ReviewExistsAsync(userId, gameId, cancellationToken);
        public Task<int> CountReviewsAsync(CancellationToken cancellationToken = default) => _read.CountReviewsAsync(cancellationToken);
    }
}
