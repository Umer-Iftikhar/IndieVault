using IndieVault.Data;
using IndieVault.Models;
using IndieVault.Repositories.Write.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IndieVault.Repositories.Write.Implementations
{
    public class ScreenshotWriteRepository : WriteRepository<Screenshot>, IScreenshotWriteRepository
    {
        public ScreenshotWriteRepository(AppDbContext context) : base(context)
        {
        }

        public async Task AddScreenshotsAsync(List<Screenshot> screenshots, CancellationToken cancellationToken = default)
        {
            await _context.Screenshots.AddRangeAsync(screenshots, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteScreenshotsByGameIdAsync(int gameId, CancellationToken cancellationToken = default)
        {
            var oldScreenshots = await _context.Screenshots.Where(s => s.GameId == gameId).ToListAsync(cancellationToken);
            _context.Screenshots.RemoveRange(oldScreenshots);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
