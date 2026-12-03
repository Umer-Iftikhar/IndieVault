using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Implementations
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly IWishlistReadRepository _read;
        private readonly IWishlistWriteRepository _write;

        public WishlistRepository(IWishlistReadRepository read, IWishlistWriteRepository write)
        {
            _read = read;
            _write = write;
        }

        public Task<Wishlist?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _read.GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => _read.ExistsAsync(id, cancellationToken);
        public Task<List<Wishlist>> GetAllAsync(CancellationToken cancellationToken = default) => _read.GetAllAsync(cancellationToken);
        public Task<Wishlist> CreateAsync(Wishlist entity, CancellationToken cancellationToken = default) => _write.CreateAsync(entity, cancellationToken);
        public Task UpdateAsync(Wishlist entity, CancellationToken cancellationToken = default) => _write.UpdateAsync(entity, cancellationToken);
        public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => _write.DeleteAsync(id, cancellationToken);

        public Task<bool> WishlistExistsAsync(string userId, int gameId, CancellationToken cancellationToken = default) => _read.WishlistExistsAsync(userId, gameId, cancellationToken);
        public Task<List<Wishlist>> GetWishlistByUserIdAsync(string userId, CancellationToken cancellationToken = default) => _read.GetWishlistByUserIdAsync(userId, cancellationToken);
        public Task<Wishlist?> GetWishlistEntryAsync(string userId, int gameId, CancellationToken cancellationToken = default) => _read.GetWishlistEntryAsync(userId, gameId, cancellationToken);
    }
}
