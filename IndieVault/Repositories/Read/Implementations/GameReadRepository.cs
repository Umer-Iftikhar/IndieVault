using IndieVault.Models;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class GameReadRepository : ReadRepositoryBase, IGameReadRepository
    {
        public GameReadRepository(IConfiguration configuration, ILogger<GameReadRepository> logger)
            : base(configuration, logger)
        {
        }

        // Flat row shape sp_GetGames returns: the game's own columns plus the related names,
        // since Dapper cannot populate nested navigation properties from a flat result set on its own.
        private class GameRow
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public DateTime ReleaseDate { get; set; }
            public int EngineId { get; set; }
            public string CoverImagePath { get; set; } = string.Empty;
            public string? DownloadLink { get; set; }
            public bool IsFeatured { get; set; }
            public DateTime CreatedDate { get; set; }
            public int GenreId { get; set; }
            public string DeveloperId { get; set; } = string.Empty;
            public int? ExternalApiId { get; set; }
            public string? ExternalApiSource { get; set; }
            public bool IsFromExternalApi { get; set; }
            public string? GenreName { get; set; }
            public string? EngineName { get; set; }
            public string? DeveloperName { get; set; }
        }

        private static Game ToGame(GameRow row)
        {
            return new Game
            {
                Id = row.Id,
                Title = row.Title,
                Description = row.Description,
                Price = row.Price,
                ReleaseDate = row.ReleaseDate,
                EngineId = row.EngineId,
                CoverImagePath = row.CoverImagePath,
                DownloadLink = row.DownloadLink,
                IsFeatured = row.IsFeatured,
                CreatedDate = row.CreatedDate,
                GenreId = row.GenreId,
                DeveloperId = row.DeveloperId,
                ExternalApiId = row.ExternalApiId,
                ExternalApiSource = row.ExternalApiSource,
                IsFromExternalApi = row.IsFromExternalApi,
                Genre = new Genre { Id = row.GenreId, Name = row.GenreName ?? string.Empty },
                Engine = new Engine { Id = row.EngineId, Name = row.EngineName ?? string.Empty }
            };
        }

        private async Task<List<Game>> QueryGamesAsync(int? gameId, string? developerId, int? externalApiId, CancellationToken cancellationToken)
        {
            var rows = await QueryListAsync<GameRow>("sp_GetGames",
                new { GameId = gameId, DeveloperId = developerId, ExternalApiId = externalApiId }, cancellationToken);
            return rows.Select(ToGame).ToList();
        }

        public async Task<Game?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var games = await QueryGamesAsync(id, null, null, cancellationToken);
            return games.FirstOrDefault();
        }

        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        {
            return (await GetByIdAsync(id, cancellationToken)) != null;
        }

        public async Task<List<Game>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await QueryGamesAsync(null, null, null, cancellationToken);
        }

        public async Task<List<Game>> GetGamesByDevIdAsync(string devId, CancellationToken cancellationToken = default)
        {
            return await QueryGamesAsync(null, devId, null, cancellationToken);
        }

        public async Task<Game?> GetGameIfOwnerAsync(int gameId, string userId, CancellationToken cancellationToken = default)
        {
            var games = await QueryGamesAsync(gameId, userId, null, cancellationToken);
            return games.FirstOrDefault();
        }

        public async Task<Game?> GetGameByExternalApiIdAsync(int externalApiId, CancellationToken cancellationToken = default)
        {
            var games = await QueryGamesAsync(null, null, externalApiId, cancellationToken);
            return games.FirstOrDefault();
        }

        public async Task<int> CountGamesAsync(CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<int>("sp_GetGameCount", new { DeveloperId = (string?)null, GenreId = (int?)null }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<int> GetGameCountByDevIdAsync(string devId, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<int>("sp_GetGameCount", new { DeveloperId = devId, GenreId = (int?)null }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<bool> GameExistsByGenreIdAsync(int genreId, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<int>("sp_GetGameCount", new { DeveloperId = (string?)null, GenreId = (int?)genreId }, cancellationToken);
            return rows.FirstOrDefault() > 0;
        }

        public async Task<bool> GameExistsByTitleOrExternalIdAsync(string title, int externalId, CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<int>("sp_GameExistsByTitleOrExternalId", new { Title = title, ExternalApiId = externalId }, cancellationToken);
            return rows.FirstOrDefault() > 0;
        }

        public async Task<Game?> GetGameWithPlatformsAndTagsAsync(int gameId, CancellationToken cancellationToken = default)
        {
            Game? game = null;
            var platformIds = new List<int>();
            var tagIds = new List<int>();

            var status = await ExecuteAsync("sp_GetGameWithPlatformsAndTags", new { GameId = gameId }, cancellationToken, async multi =>
            {
                var rows = (await multi.ReadAsync<GameRow>()).ToList();
                game = rows.Select(ToGame).FirstOrDefault();

                var platforms = (await multi.ReadAsync<(int GameId, int PlatformId)>()).ToList();
                platformIds = platforms.Select(p => p.PlatformId).ToList();

                var tags = (await multi.ReadAsync<(int GameId, int TagId)>()).ToList();
                tagIds = tags.Select(t => t.TagId).ToList();
            });
            ThrowIfFailed("sp_GetGameWithPlatformsAndTags", status);

            if (game == null)
            {
                return null;
            }

            game.GamePlatforms = platformIds.Select(id => new GamePlatform { GameId = game.Id, PlatformId = id }).ToList();
            game.GameTags = tagIds.Select(id => new GameTag { GameId = game.Id, TagId = id }).ToList();
            return game;
        }

        public async Task<Game?> GetGameWithDetailsAsync(int gameId, CancellationToken cancellationToken = default)
        {
            Game? game = null;
            var platformNames = new List<string>();
            var tagNames = new List<string>();
            var screenshots = new List<Screenshot>();
            var reviews = new List<Review>();

            var status = await ExecuteAsync("sp_GetGameDetails", new { GameId = gameId }, cancellationToken, async multi =>
            {
                var rows = (await multi.ReadAsync<DetailsRow>()).ToList();
                var row = rows.FirstOrDefault();
                if (row != null)
                {
                    game = new Game
                    {
                        Id = row.Id,
                        Title = row.Title,
                        Description = row.Description,
                        Price = row.Price,
                        ReleaseDate = row.ReleaseDate,
                        CoverImagePath = row.CoverImagePath,
                        DownloadLink = row.DownloadLink,
                        DeveloperId = row.DeveloperId,
                        IsFromExternalApi = row.IsFromExternalApi,
                        Developer = new ApplicationUser { Id = row.DeveloperId, UserName = row.DeveloperName ?? string.Empty },
                        Genre = new Genre { Name = row.GenreName ?? string.Empty },
                        Engine = new Engine { Name = row.EngineName ?? string.Empty }
                    };
                }

                platformNames = (await multi.ReadAsync<string>()).ToList();
                tagNames = (await multi.ReadAsync<string>()).ToList();

                var screenshotRows = (await multi.ReadAsync<ScreenshotRow>()).ToList();
                screenshots = screenshotRows.Select(s => new Screenshot { Id = s.Id, ImagePath = s.ImagePath, GameId = gameId }).ToList();

                var reviewRows = (await multi.ReadAsync<ReviewRow>()).ToList();
                reviews = reviewRows.Select(r => new Review
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    User = new ApplicationUser { Id = r.UserId, UserName = r.ReviewerName ?? string.Empty },
                    Rating = r.Rating,
                    Comment = r.Comment,
                    ReviewDate = r.ReviewDate,
                    GameId = gameId
                }).ToList();
            });
            ThrowIfFailed("sp_GetGameDetails", status);

            if (game == null)
            {
                return null;
            }

            game.GamePlatforms = platformNames.Select(name => new GamePlatform { GameId = game.Id, Platform = new Platform { Name = name } }).ToList();
            game.GameTags = tagNames.Select(name => new GameTag { GameId = game.Id, Tag = new Tag { Name = name } }).ToList();
            game.Screenshots = screenshots;
            game.Reviews = reviews;
            return game;
        }

        private class DetailsRow
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public DateTime ReleaseDate { get; set; }
            public string CoverImagePath { get; set; } = string.Empty;
            public string? DownloadLink { get; set; }
            public string DeveloperId { get; set; } = string.Empty;
            public string? DeveloperName { get; set; }
            public string? GenreName { get; set; }
            public string? EngineName { get; set; }
            public bool IsFromExternalApi { get; set; }
        }

        private class ScreenshotRow
        {
            public int Id { get; set; }
            public string ImagePath { get; set; } = string.Empty;
        }

        private class ReviewRow
        {
            public int Id { get; set; }
            public string UserId { get; set; } = string.Empty;
            public string? ReviewerName { get; set; }
            public int Rating { get; set; }
            public string? Comment { get; set; }
            public DateTime ReviewDate { get; set; }
        }
    }
}
