using IndieVault.Models;

namespace IndieVault.Repositories.Read.Interfaces
{
    public interface IGameReadRepository : IReadRepository<Game>
    {
        Task<List<Game>> GetGamesByDevIdAsync(string devId, CancellationToken cancellationToken = default);
        Task<Game?> GetGameIfOwnerAsync(int gameId, string userId, CancellationToken cancellationToken = default);
        Task<Game?> GetGameWithPlatformsAndTagsAsync(int gameId, CancellationToken cancellationToken = default);
        Task<Game?> GetGameWithDetailsAsync(int gameId, CancellationToken cancellationToken = default);
        Task<int> GetGameCountByDevIdAsync(string devId, CancellationToken cancellationToken = default);
        Task<bool> GameExistsByGenreIdAsync(int genreId, CancellationToken cancellationToken = default);
        Task<int> CountGamesAsync(CancellationToken cancellationToken = default);
        Task<Game?> GetGameByExternalApiIdAsync(int externalApiId, CancellationToken cancellationToken = default);
        Task<bool> GameExistsByTitleOrExternalIdAsync(string title, int externalId, CancellationToken cancellationToken = default);
    }
}
