using IndieVault.Caching;
using IndieVault.DTOs;
using IndieVault.Enums;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace IndieVault.Services.Implementations
{
    public class GameBrowseService : IGameBrowseService
    {
        private readonly IGameBrowseRepository _gameBrowseRepository;
        private readonly IMemoryCache _memoryCache;

        public GameBrowseService(IGameBrowseRepository gameBrowseRepository, IMemoryCache memoryCache)
        {
            _gameBrowseRepository = gameBrowseRepository;
            _memoryCache = memoryCache;
        }

        // Search results depend on every filter, so they are always read fresh from the database
        public async Task<(List<GameBrowseDto> Games, int TotalCount)> GetBrowseGamesAsync(int pageNumber, int pageSize, string? searchTerm, decimal? minPrice, decimal? maxPrice, int? genreId, List<int>? platformIds, SortBy sortBy, CancellationToken cancellationToken = default)
        {
            return await _gameBrowseRepository.GetPagedGamesAsync(pageNumber, pageSize, searchTerm, minPrice, maxPrice, genreId, platformIds, sortBy, cancellationToken);
        }

        // Cached: the carousel is on every home page load. Cleared when a game is featured, edited, deleted or reviewed.
        public async Task<IEnumerable<FeaturedGameDto>> GetFeaturedGamesAsync(CancellationToken cancellationToken = default)
        {
            if (_memoryCache.TryGetValue(CacheKeys.FeaturedGames, out List<FeaturedGameDto>? cached) && cached != null)
            {
                return cached;
            }

            var featuredGames = (await _gameBrowseRepository.GetFeaturedGamesAsync(cancellationToken)).ToList();
            _memoryCache.Set(CacheKeys.FeaturedGames, featuredGames, CacheKeys.FeaturedGamesDuration);
            return featuredGames;
        }

        // Cached: the filter lists rarely change. Cleared when an admin adds or deletes a genre.
        public async Task<List<LookupDto>> GetGenreListAsync(CancellationToken cancellationToken = default)
        {
            if (_memoryCache.TryGetValue(CacheKeys.GenreLookups, out List<LookupDto>? cached) && cached != null)
            {
                return cached;
            }

            var genres = await _gameBrowseRepository.GetGenreLookupsAsync(cancellationToken);
            _memoryCache.Set(CacheKeys.GenreLookups, genres, CacheKeys.LookupDuration);
            return genres;
        }

        public async Task<List<LookupDto>> GetPlatformListAsync(CancellationToken cancellationToken = default)
        {
            if (_memoryCache.TryGetValue(CacheKeys.PlatformLookups, out List<LookupDto>? cached) && cached != null)
            {
                return cached;
            }

            var platforms = await _gameBrowseRepository.GetPlatformLookupsAsync(cancellationToken);
            _memoryCache.Set(CacheKeys.PlatformLookups, platforms, CacheKeys.LookupDuration);
            return platforms;
        }
    }
}
