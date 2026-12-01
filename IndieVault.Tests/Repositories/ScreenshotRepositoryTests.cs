using IndieVault.Models;
using IndieVault.Repositories.Write.Implementations;
using IndieVault.Tests.TestHelpers;
using Microsoft.EntityFrameworkCore;

namespace IndieVault.Tests.Repositories
{
    // AddScreenshotsAsync and DeleteScreenshotsByGameIdAsync are unchanged EF Core logic, just
    // relocated to ScreenshotWriteRepository, so they are still tested against EF Core InMemory.
    // Reading screenshots back is now Dapper + a stored procedure (ScreenshotReadRepository) and
    // is not covered by an InMemory-provider unit test.
    public class ScreenshotRepositoryTests
    {
        [Fact]
        public async Task AddScreenshotsAsync_SavesAll()
        {
            using var context = InMemoryContext.Create();
            var data = new TestData(context);
            var game = data.AddGame();
            var repository = new ScreenshotWriteRepository(context);

            await repository.AddScreenshotsAsync(new List<Screenshot>
            {
                new() { GameId = game.Id, ImagePath = "/images/games/1/screen_1.png" },
                new() { GameId = game.Id, ImagePath = "/images/games/1/screen_2.png" }
            });

            Assert.Equal(2, await context.Screenshots.CountAsync(s => s.GameId == game.Id));
        }

        [Fact]
        public async Task DeleteScreenshotsByGameIdAsync_RemovesOnlyThatGamesScreenshots()
        {
            using var context = InMemoryContext.Create();
            var data = new TestData(context);
            var first = data.AddGame("First");
            var second = data.AddGame("Second");
            context.Screenshots.AddRange(
                new Screenshot { GameId = first.Id, ImagePath = "a.png" },
                new Screenshot { GameId = first.Id, ImagePath = "b.png" },
                new Screenshot { GameId = second.Id, ImagePath = "c.png" });
            context.SaveChanges();
            var repository = new ScreenshotWriteRepository(context);

            await repository.DeleteScreenshotsByGameIdAsync(first.Id);

            Assert.Empty(await context.Screenshots.Where(s => s.GameId == first.Id).ToListAsync());
            Assert.Single(await context.Screenshots.Where(s => s.GameId == second.Id).ToListAsync());
        }
    }
}
