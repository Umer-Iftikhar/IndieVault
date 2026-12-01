using IndieVault.DTOs;
using IndieVault.Models;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class RecommendationRepository : ReadRepositoryBase, IRecommendationRepository
    {
        public RecommendationRepository(IConfiguration configuration, ILogger<RecommendationRepository> logger)
            : base(configuration, logger)
        {
        }

        public async Task<List<int>> GetKnownGameIdsAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<int>("sp_GetKnownGameIds", new { UserId = userId }, cancellationToken);
        }

        private class LikedGameRow
        {
            public int Id { get; set; }
            public string? GenreName { get; set; }
        }

        private class TagRow
        {
            public int GameId { get; set; }
            public string TagName { get; set; } = string.Empty;
        }

        public async Task<List<Game>> GetGamesUserLikedAsync(string userId, CancellationToken cancellationToken = default)
        {
            var games = new List<Game>();

            var status = await ExecuteAsync("sp_GetLikedGames", new { UserId = userId }, cancellationToken, async multi =>
            {
                var gameRows = (await multi.ReadAsync<LikedGameRow>()).ToList();
                var tagRows = (await multi.ReadAsync<TagRow>()).ToList();

                games = gameRows.Select(g => new Game
                {
                    Id = g.Id,
                    Genre = new Genre { Name = g.GenreName ?? string.Empty },
                    GameTags = tagRows.Where(t => t.GameId == g.Id)
                        .Select(t => new GameTag { GameId = g.Id, Tag = new Tag { Name = t.TagName } })
                        .ToList()
                }).ToList();
            });
            ThrowIfFailed("sp_GetLikedGames", status);

            return games;
        }

        private class CandidateRow
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public DateTime ReleaseDate { get; set; }
            public string CoverImagePath { get; set; } = string.Empty;
            public string? Developer { get; set; }
            public string? GenreName { get; set; }
            public double AverageRating { get; set; }
        }

        public async Task<List<RecommendationCandidateDto>> GetCandidateGamesAsync(List<int> excludedGameIds, int maxCount, CancellationToken cancellationToken = default)
        {
            var excludedCsv = excludedGameIds.Count == 0 ? null : string.Join(",", excludedGameIds);
            var candidates = new List<RecommendationCandidateDto>();

            var status = await ExecuteAsync("sp_GetCandidateGames", new { ExcludedGameIdsCsv = excludedCsv, MaxCount = maxCount }, cancellationToken, async multi =>
            {
                var rows = (await multi.ReadAsync<CandidateRow>()).ToList();
                var tagRows = (await multi.ReadAsync<TagRow>()).ToList();

                candidates = rows.Select(r => new RecommendationCandidateDto
                {
                    Id = r.Id,
                    Title = r.Title,
                    Description = r.Description,
                    Price = r.Price,
                    ReleaseDate = r.ReleaseDate,
                    CoverImagePath = r.CoverImagePath,
                    Developer = r.Developer ?? string.Empty,
                    GenreName = r.GenreName ?? string.Empty,
                    Tags = tagRows.Where(t => t.GameId == r.Id).Select(t => t.TagName).ToList(),
                    AverageRating = r.AverageRating
                }).ToList();
            });
            ThrowIfFailed("sp_GetCandidateGames", status);

            return candidates;
        }
    }
}
