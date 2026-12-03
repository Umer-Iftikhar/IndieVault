using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Interfaces;

namespace IndieVault.Repositories.Implementations
{
    public class GameRepository : IGameRepository
    {
        private readonly IGameReadRepository _read;
        private readonly IGameWriteRepository _write;

        public GameRepository(IGameReadRepository read, IGameWriteRepository write)
        {
            _read = read;
            _write = write;
        }

        public Task<Game?> GetByIdAsync(int id, CancellationToken cancellationToken = default) => _read.GetByIdAsync(id, cancellationToken);
        public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) => _read.ExistsAsync(id, cancellationToken);
        public Task<List<Game>> GetAllAsync(CancellationToken cancellationToken = default) => _read.GetAllAsync(cancellationToken);
        public Task<Game> CreateAsync(Game entity, CancellationToken cancellationToken = default) => _write.CreateAsync(entity, cancellationToken);
        public Task UpdateAsync(Game entity, CancellationToken cancellationToken = default) => _write.UpdateAsync(entity, cancellationToken);
        public Task UpdateWithPlatformsAndTagsAsync(Game game, CancellationToken cancellationToken = default) => _write.UpdateWithPlatformsAndTagsAsync(game, cancellationToken);
        public Task DeleteAsync(int id, CancellationToken cancellationToken = default) => _write.DeleteAsync(id, cancellationToken);

        public Task<List<Game>> GetGamesByDevIdAsync(string devId, CancellationToken cancellationToken = default) => _read.GetGamesByDevIdAsync(devId, cancellationToken);
        public Task<Game?> GetGameIfOwnerAsync(int gameId, string userId, CancellationToken cancellationToken = default) => _read.GetGameIfOwnerAsync(gameId, userId, cancellationToken);
        public Task<Game?> GetGameWithPlatformsAndTagsAsync(int gameId, CancellationToken cancellationToken = default) => _read.GetGameWithPlatformsAndTagsAsync(gameId, cancellationToken);
        public Task<Game?> GetGameWithDetailsAsync(int gameId, CancellationToken cancellationToken = default) => _read.GetGameWithDetailsAsync(gameId, cancellationToken);
        public Task<int> GetGameCountByDevIdAsync(string devId, CancellationToken cancellationToken = default) => _read.GetGameCountByDevIdAsync(devId, cancellationToken);
        public Task<bool> GameExistsByGenreIdAsync(int genreId, CancellationToken cancellationToken = default) => _read.GameExistsByGenreIdAsync(genreId, cancellationToken);
        public Task<int> CountGamesAsync(CancellationToken cancellationToken = default) => _read.CountGamesAsync(cancellationToken);
        public Task<Game?> GetGameByExternalApiIdAsync(int externalApiId, CancellationToken cancellationToken = default) => _read.GetGameByExternalApiIdAsync(externalApiId, cancellationToken);
        public Task<bool> GameExistsByTitleOrExternalIdAsync(string title, int externalId, CancellationToken cancellationToken = default) => _read.GameExistsByTitleOrExternalIdAsync(title, externalId, cancellationToken);
    }
}
