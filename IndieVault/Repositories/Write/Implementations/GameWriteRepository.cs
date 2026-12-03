using IndieVault.Data;
using IndieVault.Models;
using IndieVault.Repositories.Write.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IndieVault.Repositories.Write.Implementations
{
    public class GameWriteRepository : WriteRepository<Game>, IGameWriteRepository
    {
        public GameWriteRepository(AppDbContext context) : base(context)
        {
        }

        // Screenshots reference games with ON DELETE RESTRICT, so they are removed together with the
        // game in one SaveChanges (one transaction). The other child tables cascade in the database.
        public override async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var game = await _context.Games
                .Include(g => g.Screenshots)
                .FirstOrDefaultAsync(g => g.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException($"Entity of type {nameof(Game)} with id {id} not found.");

            _context.Screenshots.RemoveRange(game.Screenshots);
            _context.Games.Remove(game);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // The game passed in is read through Dapper, so EF is not tracking it or its old platform/tag rows.
        // Load the tracked game, copy the edited values onto it, and add/remove only the links that changed.
        public async Task UpdateWithPlatformsAndTagsAsync(Game game, CancellationToken cancellationToken = default)
        {
            var tracked = await _context.Games
                .Include(g => g.GamePlatforms)
                .Include(g => g.GameTags)
                .FirstOrDefaultAsync(g => g.Id == game.Id, cancellationToken)
                ?? throw new KeyNotFoundException($"Entity of type {nameof(Game)} with id {game.Id} not found.");

            _context.Entry(tracked).CurrentValues.SetValues(game);

            var platformIds = game.GamePlatforms.Select(gp => gp.PlatformId).ToHashSet();
            tracked.GamePlatforms.RemoveAll(gp => !platformIds.Contains(gp.PlatformId));
            foreach (var platformId in platformIds.Where(id => tracked.GamePlatforms.All(gp => gp.PlatformId != id)))
            {
                tracked.GamePlatforms.Add(new GamePlatform { GameId = tracked.Id, PlatformId = platformId });
            }

            var tagIds = game.GameTags.Select(gt => gt.TagId).ToHashSet();
            tracked.GameTags.RemoveAll(gt => !tagIds.Contains(gt.TagId));
            foreach (var tagId in tagIds.Where(id => tracked.GameTags.All(gt => gt.TagId != id)))
            {
                tracked.GameTags.Add(new GameTag { GameId = tracked.Id, TagId = tagId });
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
