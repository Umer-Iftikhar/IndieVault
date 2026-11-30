using IndieVault.Data;
using IndieVault.Models;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Write.Implementations
{
    public class WishlistWriteRepository : WriteRepository<Wishlist>, IWishlistWriteRepository
    {
        public WishlistWriteRepository(AppDbContext context) : base(context)
        {
        }
    }
}
