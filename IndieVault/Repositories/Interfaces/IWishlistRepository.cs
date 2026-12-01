using IndieVault.Models;

namespace IndieVault.Repositories.Interfaces
{
    public interface IWishlistRepository : IRepository<Wishlist>
    {
        Task<bool> WishlistExistsAsync(string userId, int gameId, CancellationToken cancellationToken = default);
        Task<List<Wishlist>> GetWishlistByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<Wishlist?> GetWishlistEntryAsync(string userId, int gameId, CancellationToken cancellationToken = default);
    }
}
