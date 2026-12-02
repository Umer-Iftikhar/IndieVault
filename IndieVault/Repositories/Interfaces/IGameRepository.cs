using IndieVault.Models;

namespace IndieVault.Repositories.Interfaces
{
    public interface IGameRepository : IRepository<Game>
    {
        Task<List<Game>> GetGamesByDevIdAsync(string devId, CancellationToken cancellationToken = default);
        Task<Game?> GetGameIfOwnerAsync(int gameId, string userId, CancellationToken cancellationToken = default);
        Task<Game?> GetGameWithPlatformsAndTagsAsync(int gameId, CancellationToken cancellationToken = default);
        // Saves an edited game and replaces its platform and tag links with the ones on the given game
        Task UpdateWithPlatformsAndTagsAsync(Game game, CancellationToken cancellationToken = default);
        Task<Game?> GetGameWithDetailsAsync(int gameId, CancellationToken cancellationToken = default);
        Task<int> GetGameCountByDevIdAsync(string devId, CancellationToken cancellationToken = default);
        Task<bool> GameExistsByGenreIdAsync(int genreId, CancellationToken cancellationToken = default);
        Task<int> CountGamesAsync(CancellationToken cancellationToken = default);

        // Check for existing game by title or external ID
        // The game imported from an external API with this id, if any
        Task<Game?> GetGameByExternalApiIdAsync(int externalApiId, CancellationToken cancellationToken = default);

        Task<bool> GameExistsByTitleOrExternalIdAsync(string title, int externalId, CancellationToken cancellationToken = default);
    }
}
