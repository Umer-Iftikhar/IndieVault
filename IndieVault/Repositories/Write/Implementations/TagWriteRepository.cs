using IndieVault.Data;
using IndieVault.Models;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Write.Implementations
{
    public class TagWriteRepository : WriteRepository<Tag>, ITagWriteRepository
    {
        public TagWriteRepository(AppDbContext context) : base(context)
        {
        }
    }
}
