using IndieVault.DTOs;
using IndieVault.Enums;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class GameBrowseRepository : ReadRepositoryBase, IGameBrowseRepository
    {
        public GameBrowseRepository(IConfiguration configuration, ILogger<GameBrowseRepository> logger)
            : base(configuration, logger)
        {
        }

        public async Task<IEnumerable<FeaturedGameDto>> GetFeaturedGamesAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<FeaturedGameDto>("sp_GetFeaturedGames", new { }, cancellationToken);
        }

        public async Task<(List<GameBrowseDto> Games, int TotalCount)> GetPagedGamesAsync(int pageNumber, int pageSize, string? searchTerm,
            decimal? minPrice, decimal? maxPrice, int? genreId, List<int>? platformIds, SortBy sortBy, CancellationToken cancellationToken = default)
        {
            // MySQL stored procedures have no table-valued parameters, so the platform filter travels
            // as a comma-separated string and the procedure matches it with FIND_IN_SET.
            var platformIdsCsv = (platformIds == null || platformIds.Count == 0) ? null : string.Join(",", platformIds);

            var games = new List<GameBrowseDto>();
            var totalCount = 0;

            var status = await ExecuteAsync("sp_GetPagedGames", new
            {
                GenreId = genreId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SearchTerm = searchTerm,
                PlatformIdsCsv = platformIdsCsv,
                SortBy = sortBy.ToString(),
                PageSize = pageSize,
                Offset = (pageNumber - 1) * pageSize
            }, cancellationToken, async multi =>
            {
                games = (await multi.ReadAsync<GameBrowseDto>()).ToList();
                totalCount = await multi.ReadFirstAsync<int>();
            });
            ThrowIfFailed("sp_GetPagedGames", status);

            return (games, totalCount);
        }

        public async Task<List<LookupDto>> GetGenreLookupsAsync(CancellationToken cancellationToken = default)
        {
            // Reuses the same procedure the genre read repository calls for a plain "get all genres".
            return await QueryListAsync<LookupDto>("sp_GetGenres", new { GenreId = (int?)null, Name = (string?)null }, cancellationToken);
        }

        public async Task<List<LookupDto>> GetPlatformLookupsAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<LookupDto>("sp_GetPlatforms", new { PlatformId = (int?)null }, cancellationToken);
        }
    }
}
