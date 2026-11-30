using IndieVault.DTOs;

namespace IndieVault.Services.Interfaces
{
    public interface IReviewService
    {
        Task GetReviewFormAsync(int id, CancellationToken cancellationToken = default);
        Task CreateReviewAsync(CreateReviewDto createReviewDto, string userId, CancellationToken cancellationToken = default);
        Task<bool> HasUserReviewedAsync(int gameId, string userId, CancellationToken cancellationToken = default);
        Task DeleteReviewAsync(int reviewId, string userId, bool isAdmin, CancellationToken cancellationToken = default);
    }
}
