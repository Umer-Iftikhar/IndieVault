using IndieVault.DTOs;
using IndieVault.Repositories.Read.Interfaces;
using Microsoft.Extensions.Logging;

namespace IndieVault.Repositories.Read.Implementations
{
    public class AdminStatisticsRepository : ReadRepositoryBase, IAdminStatisticsRepository
    {
        public AdminStatisticsRepository(IConfiguration configuration, ILogger<AdminStatisticsRepository> logger)
            : base(configuration, logger)
        {
        }

        public async Task<MostWishlistedGameDto?> MostWishlistedGameAsync(CancellationToken cancellationToken = default)
        {
            var rows = await QueryListAsync<MostWishlistedGameDto>("sp_GetMostWishlistedGame", new { }, cancellationToken);
            return rows.FirstOrDefault();
        }

        public async Task<List<UserByRoleDto>> GetUsersByRoleAsync(CancellationToken cancellationToken = default)
        {
            return await QueryListAsync<UserByRoleDto>("sp_GetUsersByRole", new { }, cancellationToken);
        }
    }
}
