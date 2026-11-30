using IndieVault.DTOs;

namespace IndieVault.Repositories.Read.Interfaces
{
    public interface IAdminStatisticsRepository
    {
        Task<MostWishlistedGameDto?> MostWishlistedGameAsync(CancellationToken cancellationToken = default);
        Task<List<UserByRoleDto>> GetUsersByRoleAsync(CancellationToken cancellationToken = default);
    }
}
