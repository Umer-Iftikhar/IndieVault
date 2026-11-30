using IndieVault.Data;
using IndieVault.Models;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Write.Implementations
{
    public class DownloadWriteRepository : WriteRepository<DownloadHistory>, IDownloadWriteRepository
    {
        public DownloadWriteRepository(AppDbContext context) : base(context)
        {
        }
    }
}
