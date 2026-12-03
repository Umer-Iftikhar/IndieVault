using IndieVault.Models;

namespace IndieVault.Repositories.Write.Interfaces
{
    public interface IGameWriteRepository : IWriteRepository<Game>
    {
        // Saves an edited game and replaces its platform and tag links with the ones on the given game
        Task UpdateWithPlatformsAndTagsAsync(Game game, CancellationToken cancellationToken = default);
    }
}
