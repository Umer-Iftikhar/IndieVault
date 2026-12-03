using IndieVault.DTOs;
using IndieVault.Enums;

namespace IndieVault.Services.Interfaces
{
    public interface IGameBrowseService
    {
        Task<List<LookupDto>> GetGenreListAsync(CancellationToken cancellationToken = default);
        Task<List<LookupDto>> GetPlatformListAsync(CancellationToken cancellationToken = default);
        Task<(List<GameBrowseDto> Games, int TotalCount)> GetBrowseGamesAsync(int pageNumber, int pageSize, string? searchTerm, decimal? minPrice, decimal? maxPrice, int? genreId, List<int>? platformIds, SortBy sortBy, CancellationToken cancellationToken = default);
        Task<IEnumerable<FeaturedGameDto>> GetFeaturedGamesAsync(CancellationToken cancellationToken = default);
    }
}
