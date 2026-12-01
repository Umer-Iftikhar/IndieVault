using IndieVault.DTOs;
using IndieVault.Enums;

namespace IndieVault.Repositories.Read.Interfaces
{
    public interface IGameBrowseRepository
    {
        Task<IEnumerable<FeaturedGameDto>> GetFeaturedGamesAsync(CancellationToken cancellationToken = default);
        Task<(List<GameBrowseDto> Games, int TotalCount)> GetPagedGamesAsync(int pageNumber, int pageSize, string? searchTerm,
            decimal? minPrice, decimal? maxPrice, int? genreId, List<int>? platformIds, SortBy sortBy, CancellationToken cancellationToken = default);
        Task<List<LookupDto>> GetGenreLookupsAsync(CancellationToken cancellationToken = default);
        Task<List<LookupDto>> GetPlatformLookupsAsync(CancellationToken cancellationToken = default);
    }
}
