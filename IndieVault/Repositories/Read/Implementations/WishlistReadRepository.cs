using IndieVault.Models;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class WishlistReadRepository : ReadRepositoryBase, IWishlistReadRepository
    {
        public WishlistReadRepository(IConfiguration configuration, ILogger<WishlistReadRepository> logger)
            : base(configuration, logger)
        {
        }

        // Flat row shape sp_GetWishlists returns: the wishlist's own columns plus the game and genre
        // columns, since Dapper cannot populate nested navigation properties from a flat result set.
        private class WishlistRow
        {
            public int Id { get; set; }
            public DateTime CreatedDate { get; set; }
            public int GameId { get; set; }
            public string UserId { get; set; } = string.Empty;
            public string? GameTitle { get; set; }
            public string? GameCoverImagePath { get; set; }
            public decimal? GamePrice { get; set; }
            public int? GameGenreId { get; set; }
            public string? GenreName { get; set; }
        }

        private static Wishlist ToWishlist(WishlistRow row)
        {
            return new Wishlist
            {
                Id = row.Id,
                CreatedDate = row.CreatedDate,
                GameId = row.GameId,
                UserId = row.UserId,
                Game = new Game
                {
                    Id = row.GameId,
                    Title = row.GameTitle ?? string.Empty,
                    CoverImagePath = row.GameCoverImagePath ?? string.Empty,
                    Price = row.GamePrice ?? 0,
                    GenreId = row.GameGenreId ?? 0,
                    Genre = new Genre { Id = row.GameGenreId ?? 0, Name = row.GenreName ?? string.Empty }
                }
            };
        }

        private async Task<List<Wishlist>> QueryWishlistsAsync(int? wishlistId, string? userId, int? gameId, CancellationToken cancellationToken)
        {
            var rows = await QueryListAsync<WishlistRow>("sp_GetWishlists",
                new { WishlistId = wishlistId, UserId = userId, GameId = gameId }, cancellationToken);
            return rows.Select(ToWishlist).ToList();
        }

        public async Task<Wishlist?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await QueryWishlistsAsync(id, null, null, cancellationToken)).FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<Wishlist>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryWishlistsAsync(null, null, null, cancellationToken);
        }

        public async Task<List<Wishlist>> GetWishlistByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await QueryWishlistsAsync(null, userId, null, cancellationToken);
        }

        public async Task<Wishlist?> GetWishlistEntryAsync(string userId, int gameId, CancellationToken cancellationToken = default)
        {
            return (await QueryWishlistsAsync(null, userId, gameId, cancellationToken)).FirstOrDefault();
        }

        public async Task<bool> WishlistExistsAsync(string userId, int gameId, CancellationToken cancellationToken = default)
        {
            return (await GetWishlistEntryAsync(userId, gameId, cancellationToken)) != null;
        }
    }
}
