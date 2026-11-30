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

        public async Task<Wishlist?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Wishlist>("sp_GetWishlists",
                new { WishlistId = (int?)id, UserId = (string?)null, GameId = (int?)null }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<Wishlist>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<Wishlist>("sp_GetWishlists",
                new { WishlistId = (int?)null, UserId = (string?)null, GameId = (int?)null }, cancellationToken);
        }

        public async Task<List<Wishlist>> GetWishlistByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<Wishlist>("sp_GetWishlists",
                new { WishlistId = (int?)null, UserId = userId, GameId = (int?)null }, cancellationToken);
        }

        public async Task<Wishlist?> GetWishlistEntryAsync(string userId, int gameId, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<Wishlist>("sp_GetWishlists",
                new { WishlistId = (int?)null, UserId = userId, GameId = (int?)gameId }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<bool> WishlistExistsAsync(string userId, int gameId, CancellationToken cancellationToken = default)
        {
            return (await GetWishlistEntryAsync(userId, gameId, cancellationToken)) != null;
        }
    }
}
