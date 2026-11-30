using IndieVault.DTOs;

namespace IndieVault.Services.Interfaces
{
    public interface IGameService
    {
        Task<GameFormDataDto> GetFormDataAsync(CancellationToken cancellationToken = default);
        Task UploadGameAsync(GameUploadDto uploadDto, string userId, CancellationToken cancellationToken = default);
        Task<List<MyGameDto>> GetMyGamesAsync(string userId, CancellationToken cancellationToken = default);
        Task DeleteGameAsync(int gameId, string userId, CancellationToken cancellationToken = default);
        Task<GameEditDto> GetGameForEditAsync(int gameId, string userId, CancellationToken cancellationToken = default);
        Task UpdateGameAsync(GameUpdateDto updateDto, string userId, CancellationToken cancellationToken = default);
        Task<GameDetailDto> GetGameDetailsAsync(int gameId, string userId, CancellationToken cancellationToken = default);

        // method to get count of all the games of a particular developer (account controller)
        Task<int> GetDevGameCountAsync(string userId, CancellationToken cancellationToken = default);

        // method to check if a game exists by title or external ID (RawgApiService)
        Task<bool> CreateGameFromApiAsync(RawgGameUploadDto dto, CancellationToken cancellationToken = default);
    }
}
