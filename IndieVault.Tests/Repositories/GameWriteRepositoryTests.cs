using IndieVault.Models;
using IndieVault.Repositories.Write.Implementations;
using IndieVault.Tests.TestHelpers;
using Microsoft.EntityFrameworkCore;

namespace IndieVault.Tests.Repositories
{
    // Games are read through Dapper, so the Game handed to the write side is never tracked by EF.
    // Each test therefore saves through a fresh context, the way a real request does.
    public class GameWriteRepositoryTests
    {
        private static int SeedGame(string dbName, int[] platformIds, int[] tagIds, int screenshots = 0)
        {
            using var context = InMemoryContext.Create(dbName);
            var data = new TestData(context);
            foreach (var id in platformIds.Concat(new[] { 2, 3 }).Distinct())
            {
                context.Platforms.Add(new Platform { Id = id, Name = $"Platform {id}" });
            }
            foreach (var id in tagIds.Concat(new[] { 6 }).Distinct())
            {
                context.Tags.Add(new Tag { Id = id, Name = $"Tag {id}" });
            }
            context.SaveChanges();

            var game = data.AddGame();
            game.GamePlatforms = platformIds.Select(id => new GamePlatform { GameId = game.Id, PlatformId = id }).ToList();
            game.GameTags = tagIds.Select(id => new GameTag { GameId = game.Id, TagId = id }).ToList();
            game.Screenshots = Enumerable.Range(1, screenshots)
                .Select(i => new Screenshot { GameId = game.Id, ImagePath = $"/images/games/{game.Id}/shot{i}.png" }).ToList();
            context.SaveChanges();
            return game.Id;
        }

        [Fact]
        public async Task UpdateWithPlatformsAndTagsAsync_UntrackedGame_ReplacesLinksAndSavesFields()
        {
            var dbName = Guid.NewGuid().ToString();
            var gameId = SeedGame(dbName, platformIds: new[] { 1, 2 }, tagIds: new[] { 5 });

            // Same shape GameReadRepository returns: a detached copy with the edits applied
            Game edited;
            using (var read = InMemoryContext.Create(dbName))
            {
                edited = await read.Games.AsNoTracking().SingleAsync(g => g.Id == gameId);
            }
            edited.Title = "Edited title";
            edited.GamePlatforms = new List<GamePlatform> { new() { PlatformId = 2 }, new() { PlatformId = 3 } };
            edited.GameTags = new List<GameTag> { new() { TagId = 6 } };

            using (var context = InMemoryContext.Create(dbName))
            {
                await new GameWriteRepository(context).UpdateWithPlatformsAndTagsAsync(edited);
            }

            using var verify = InMemoryContext.Create(dbName);
            var saved = await verify.Games.Include(g => g.GamePlatforms).Include(g => g.GameTags).SingleAsync(g => g.Id == gameId);
            Assert.Equal("Edited title", saved.Title);
            Assert.Equal(new[] { 2, 3 }, saved.GamePlatforms.Select(gp => gp.PlatformId).OrderBy(id => id));
            Assert.Equal(new[] { 6 }, saved.GameTags.Select(gt => gt.TagId));
        }

        [Fact]
        public async Task UpdateWithPlatformsAndTagsAsync_MissingGame_Throws()
        {
            using var context = InMemoryContext.Create();

            await Assert.ThrowsAsync<KeyNotFoundException>(() =>
                new GameWriteRepository(context).UpdateWithPlatformsAndTagsAsync(new Game { Id = 999 }));
        }

        [Fact]
        public async Task DeleteAsync_RemovesGameAndItsScreenshots()
        {
            var dbName = Guid.NewGuid().ToString();
            var gameId = SeedGame(dbName, platformIds: new[] { 1 }, tagIds: new[] { 5 }, screenshots: 2);

            using (var context = InMemoryContext.Create(dbName))
            {
                await new GameWriteRepository(context).DeleteAsync(gameId);
            }

            using var verify = InMemoryContext.Create(dbName);
            Assert.False(await verify.Games.AnyAsync(g => g.Id == gameId));
            Assert.False(await verify.Screenshots.AnyAsync(s => s.GameId == gameId));
        }

        [Fact]
        public async Task DeleteAsync_MissingGame_Throws()
        {
            using var context = InMemoryContext.Create();

            await Assert.ThrowsAsync<KeyNotFoundException>(() => new GameWriteRepository(context).DeleteAsync(999));
        }
    }
}
