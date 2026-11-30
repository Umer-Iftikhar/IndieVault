using IndieVault.DTOs;

namespace IndieVault.Services.Interfaces
{
    public interface IWishlistService
    {
        Task AddToWishlistAsync(int gameId, string userId, CancellationToken cancellationToken = default);
        Task RemoveFromWishlistAsync(int gameId, string userId, CancellationToken cancellationToken = default);
        Task<List<WishlistItemDto>> GetUserWishlistAsync(string userId, CancellationToken cancellationToken = default);
    }
}
