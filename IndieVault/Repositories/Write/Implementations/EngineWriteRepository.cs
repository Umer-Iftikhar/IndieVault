using IndieVault.Data;
using IndieVault.Models;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Write.Implementations
{
    public class EngineWriteRepository : WriteRepository<Engine>, IEngineWriteRepository
    {
        public EngineWriteRepository(AppDbContext context) : base(context)
        {
        }
    }
}
