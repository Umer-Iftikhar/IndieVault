using IndieVault.DTOs;

namespace IndieVault.Services.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardDto> GetAdminDashboardDataAsync(CancellationToken cancellationToken = default);
        Task AdminCreateGenreAsync(string genreName, CancellationToken cancellationToken = default);
        Task<bool> GenreExistsAsync(string genreName, CancellationToken cancellationToken = default);
        Task AdminDeleteGenreAsync(int genreId, CancellationToken cancellationToken = default);
        Task IsGameFeatureAsync(int gameId, CancellationToken cancellationToken = default);
        Task<LookupDto> GetGenreByIdAsync(int genreId, CancellationToken cancellationToken = default);
    }
}
