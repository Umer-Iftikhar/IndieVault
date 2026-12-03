using IndieVault.Models;
using IndieVault.Repositories.Implementations;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Interfaces;
using Moq;

namespace IndieVault.Tests.Repositories
{
    // Each facade (e.g. GameRepository) only composes a read repository (Dapper + stored
    // procedures) and a write repository (EF Core, unchanged) behind the original interface.
    // These tests prove the wiring - that every call reaches the right side - without a live
    // database; the read and write repositories themselves are exercised separately
    // (WriteRepositoryTests against EF InMemory; the read repositories need a real MySQL
    // instance with the stored procedures applied, which this test project does not provide).
    public class RepositoryFacadeTests
    {
        [Fact]
        public async Task GenreRepository_DelegatesToReadAndWrite()
        {
            var read = new Mock<IGenreReadRepository>();
            var write = new Mock<IGenreWriteRepository>();
            var genre = new Genre { Id = 1, Name = "Action" };
            read.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(genre);
            read.Setup(r => r.GetGenreByNameAsync("Action", It.IsAny<CancellationToken>())).ReturnsAsync(genre);
            var repository = new GenreRepository(read.Object, write.Object);

            Assert.Same(genre, await repository.GetByIdAsync(1));
            Assert.True(await repository.GenreExistsByNameAsync("Action"));
            await repository.CreateAsync(genre);
            write.Verify(w => w.CreateAsync(genre, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task EngineRepository_DelegatesToReadAndWrite()
        {
            var read = new Mock<IEngineReadRepository>();
            var write = new Mock<IEngineWriteRepository>();
            var engine = new Engine { Id = 2, Name = "Unity" };
            read.Setup(r => r.GetEngineByNameAsync("Unity", It.IsAny<CancellationToken>())).ReturnsAsync(engine);
            var repository = new EngineRepository(read.Object, write.Object);

            Assert.Same(engine, await repository.GetEngineByNameAsync("Unity"));
            await repository.DeleteAsync(2);
            write.Verify(w => w.DeleteAsync(2, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task GameRepository_DelegatesToReadAndWrite()
        {
            var read = new Mock<IGameReadRepository>();
            var write = new Mock<IGameWriteRepository>();
            var game = new Game { Id = 3, Title = "Hades" };
            read.Setup(r => r.GetGameIfOwnerAsync(3, "dev-1", It.IsAny<CancellationToken>())).ReturnsAsync(game);
            read.Setup(r => r.GetGameWithDetailsAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(game);
            var repository = new GameRepository(read.Object, write.Object);

            Assert.Same(game, await repository.GetGameIfOwnerAsync(3, "dev-1"));
            Assert.Same(game, await repository.GetGameWithDetailsAsync(3));
            await repository.UpdateAsync(game);
            write.Verify(w => w.UpdateAsync(game, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ReviewRepository_DelegatesToReadAndWrite()
        {
            var read = new Mock<IReviewReadRepository>();
            var write = new Mock<IReviewWriteRepository>();
            read.Setup(r => r.ReviewExistsAsync("player-1", 5, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            read.Setup(r => r.CountReviewsAsync(It.IsAny<CancellationToken>())).ReturnsAsync(7);
            var repository = new ReviewRepository(read.Object, write.Object);

            Assert.True(await repository.ReviewExistsAsync("player-1", 5));
            Assert.Equal(7, await repository.CountReviewsAsync());
        }

        [Fact]
        public async Task WishlistRepository_DelegatesToReadAndWrite()
        {
            var read = new Mock<IWishlistReadRepository>();
            var write = new Mock<IWishlistWriteRepository>();
            var entry = new Wishlist { Id = 9, GameId = 5, UserId = "player-1" };
            read.Setup(r => r.GetWishlistEntryAsync("player-1", 5, It.IsAny<CancellationToken>())).ReturnsAsync(entry);
            var repository = new WishlistRepository(read.Object, write.Object);

            Assert.Same(entry, await repository.GetWishlistEntryAsync("player-1", 5));
        }

        [Fact]
        public async Task DownloadRepository_DelegatesToReadAndWrite()
        {
            var read = new Mock<IDownloadReadRepository>();
            var write = new Mock<IDownloadWriteRepository>();
            var history = new List<DownloadHistory> { new() { Id = 1, UserId = "player-1" } };
            read.Setup(r => r.GetDownloadHistoryByUserIdAsync("player-1", It.IsAny<CancellationToken>())).ReturnsAsync(history);
            var repository = new DownloadRepository(read.Object, write.Object);

            Assert.Same(history, await repository.GetDownloadHistoryByUserIdAsync("player-1"));
        }

        [Fact]
        public async Task ScreenshotRepository_DelegatesToReadAndWrite()
        {
            var read = new Mock<IScreenshotReadRepository>();
            var write = new Mock<IScreenshotWriteRepository>();
            var screenshots = new List<Screenshot> { new() { Id = 1, GameId = 4 } };
            read.Setup(r => r.GetScreenshotsByGameIdAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(screenshots);
            var repository = new ScreenshotRepository(read.Object, write.Object);

            Assert.Same(screenshots, await repository.GetScreenshotsByGameIdAsync(4));
            await repository.DeleteScreenshotsByGameIdAsync(4);
            write.Verify(w => w.DeleteScreenshotsByGameIdAsync(4, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task PlatformAndTagRepositories_DelegateToReadAndWrite()
        {
            var platformRead = new Mock<IPlatformReadRepository>();
            var platformWrite = new Mock<IPlatformWriteRepository>();
            var platforms = new List<Platform> { new() { Id = 1, Name = "Windows" } };
            platformRead.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(platforms);

            var tagRead = new Mock<ITagReadRepository>();
            var tagWrite = new Mock<ITagWriteRepository>();
            var tags = new List<Tag> { new() { Id = 1, Name = "Roguelike" } };
            tagRead.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(tags);

            var platformRepository = new PlatformRepository(platformRead.Object, platformWrite.Object);
            var tagRepository = new TagRepository(tagRead.Object, tagWrite.Object);

            Assert.Same(platforms, await platformRepository.GetAllAsync());
            Assert.Same(tags, await tagRepository.GetAllAsync());
        }
    }
}
