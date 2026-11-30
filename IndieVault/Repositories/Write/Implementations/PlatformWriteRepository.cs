using IndieVault.Data;
using IndieVault.Models;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Write.Implementations
{
    public class PlatformWriteRepository : WriteRepository<Platform>, IPlatformWriteRepository
    {
        public PlatformWriteRepository(AppDbContext context) : base(context)
        {
        }
    }
}
