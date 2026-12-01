using IndieVault.Data;
using IndieVault.Models;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Write.Implementations
{
    public class GameWriteRepository : WriteRepository<Game>, IGameWriteRepository
    {
        public GameWriteRepository(AppDbContext context) : base(context)
        {
        }
    }
}
