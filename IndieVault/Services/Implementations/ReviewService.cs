using IndieVault.Caching;
using IndieVault.DTOs;
using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace IndieVault.Services.Implementations
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IGameRepository _gameRepository;
        private readonly ILogger<ReviewService> _logger;
        private readonly IMemoryCache _memoryCache;
        public ReviewService(IReviewRepository reviewRepository, IGameRepository gameRepository, ILogger<ReviewService> logger, IMemoryCache memoryCache)
        {
            _reviewRepository = reviewRepository;
            _gameRepository = gameRepository;
            _logger = logger;
            _memoryCache = memoryCache;
        }

        public async Task<bool> HasUserReviewedAsync(int gameId, string userId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Checking if user {UserId} has reviewed game {GameId}", userId, gameId);

            var result = await _reviewRepository.ReviewExistsAsync(userId, gameId, cancellationToken);

            _logger.LogInformation("User {UserId} review exists for game {GameId}: {Exists}", userId, gameId, result);

            return result;
        }
        public async Task GetReviewFormAsync(int id, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Validating game existence for review form, GameId: {GameId}", id);

            bool gameExists = await _gameRepository.ExistsAsync(id, cancellationToken);
            if (!gameExists)
            {
                _logger.LogWarning("Review form requested for non-existent game {GameId}", id);
                throw new KeyNotFoundException("Game not found.");
            }
            _logger.LogInformation("Game {GameId} exists, returning review form", id);
        }
        public async Task CreateReviewAsync(CreateReviewDto createReviewDto, string userId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("User {UserId} creating review for game {GameId} with rating {Rating}", userId, createReviewDto.GameId, createReviewDto.Rating);

            try
            {
                var review = new Review
                {
                    GameId = createReviewDto.GameId,
                    UserId = userId,
                    Rating = createReviewDto.Rating,
                    Comment = createReviewDto.Comment,
                    ReviewDate = DateTime.UtcNow
                };
                await _reviewRepository.CreateAsync(review, cancellationToken);
                InvalidateReviewCaches(createReviewDto.GameId);
                _logger.LogInformation("Review created successfully for game {GameId} by user {UserId}", createReviewDto.GameId, userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create review for game {GameId} by user {UserId}", createReviewDto.GameId, userId);
                throw; // Re-throw to let caller handle
            }
        }
        public async Task DeleteReviewAsync(int reviewId, string userId, bool isAdmin, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("User {UserId} (IsAdmin: {IsAdmin}) attempting to delete review {ReviewId}", userId, isAdmin, reviewId);
            
            var review = await _reviewRepository.GetByIdAsync(reviewId, cancellationToken);


            if (review == null)
            {
                _logger.LogWarning("Delete failed: Review {ReviewId} not found", reviewId);
                throw new KeyNotFoundException("Review not found.");
            }
            if (review.UserId != userId && !isAdmin)
            {
                _logger.LogWarning("Unauthorized delete attempt on review {ReviewId} by user {UserId} (Owner: {OwnerId})", reviewId, userId, review.UserId);
                throw new UnauthorizedAccessException("You do not have permission to delete this review.");
            }
            await _reviewRepository.DeleteAsync(reviewId, cancellationToken);
            InvalidateReviewCaches(review.GameId);
            _logger.LogInformation("Review {ReviewId} deleted successfully by user {UserId}", reviewId, userId); 
        }

        // A review is shown on the game's details page and changes its average rating in the carousel
        private void InvalidateReviewCaches(int gameId)
        {
            _memoryCache.Remove(CacheKeys.GameDetails(gameId));
            _memoryCache.Remove(CacheKeys.FeaturedGames);
        }
    }
}
