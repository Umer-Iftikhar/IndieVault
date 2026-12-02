using IndieVault.Areas.Admin.Controllers;
using IndieVault.DTOs;
using IndieVault.Services.Interfaces;
using IndieVault.Services.Interfaces.ExternalApis;
using IndieVault.Tests.TestHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace IndieVault.Tests.Controllers
{
    public class DashboardControllerTests
    {
        private readonly Mock<IAdminService> _service = new();
        private readonly Mock<IRawgApiService> _rawg = new();
        private readonly DashboardController _controller;

        public DashboardControllerTests()
        {
            _controller = new DashboardController(_service.Object, _rawg.Object, NullLogger<DashboardController>.Instance)
            {
                ControllerContext = IdentityMocks.ControllerContextFor(IdentityMocks.User("admin-1", "admin", "Admin"))
            }.WithTempData();
        }

        [Fact]
        public async Task Index_MapsServiceDataToViewModel()
        {
            _service.Setup(s => s.GetAdminDashboardDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new AdminDashboardDto
            {
                TotalGames = 50,
                TotalReviews = 120,
                MostWishlistedGame = new MostWishlistedGameDto { Title = "Hades", WishlistCount = 9 },
                UsersByRole = new List<UserByRoleDto> { new() { RoleName = "Player", UserCount = 20 } },
                Genres = new List<LookupDto> { new() { Id = 1, Name = "Action" } },
                Games = new List<AdminGameDto> { new() { Id = 1, Title = "Hades", IsFeatured = true } }
            });

            var result = await _controller.Index(CancellationToken.None);

            var model = Assert.IsType<IndieVault.ViewModels.AdminDashboardViewModel>(Assert.IsType<ViewResult>(result).Model);
            Assert.Equal("admin", model.AdminName);
            Assert.Equal(50, model.TotalGames);
            Assert.Equal(120, model.TotalReviews);
            Assert.Equal("Hades", model.MostWishlistedGames.Title);
            Assert.Single(model.UsersByRole);
            Assert.Single(model.Genres);
            Assert.True(Assert.Single(model.Games).IsFeatured);
        }

        [Fact]
        public async Task ToggleFeature_TogglesAndReturnsToIndex()
        {
            var result = await _controller.ToggleFeature(4, CancellationToken.None);

            Assert.Equal(nameof(DashboardController.Index), Assert.IsType<RedirectToActionResult>(result).ActionName);
            _service.Verify(s => s.IsGameFeatureAsync(4, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task ToggleFeature_AjaxRequest_ReturnsJsonWithNewState()
        {
            _service.Setup(s => s.IsGameFeatureAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            _controller.ControllerContext.HttpContext.Request.Headers["X-Requested-With"] = "XMLHttpRequest";

            var result = await _controller.ToggleFeature(4, CancellationToken.None);

            var json = Assert.IsType<JsonResult>(result);
            Assert.Equal(true, json.Value!.GetType().GetProperty("success")!.GetValue(json.Value));
            Assert.Equal(true, json.Value!.GetType().GetProperty("isFeatured")!.GetValue(json.Value));
        }

        [Fact]
        public async Task ToggleFeature_AjaxRequest_MissingGame_ReturnsJsonFailure()
        {
            _service.Setup(s => s.IsGameFeatureAsync(99, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new KeyNotFoundException("Game not found."));
            _controller.ControllerContext.HttpContext.Request.Headers["X-Requested-With"] = "XMLHttpRequest";

            var result = await _controller.ToggleFeature(99, CancellationToken.None);

            var json = Assert.IsType<JsonResult>(result);
            Assert.Equal(false, json.Value!.GetType().GetProperty("success")!.GetValue(json.Value));
        }

        [Fact]
        public async Task SyncGames_Success_ReportsCountsAndRedirects()
        {
            _rawg.Setup(r => r.SynchronizeGamesFromApiAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new RawgSyncResultDto { Imported = 5, LinksUpdated = 3 });

            var result = await _controller.SyncGames(CancellationToken.None);

            Assert.Equal(nameof(DashboardController.Index), Assert.IsType<RedirectToActionResult>(result).ActionName);
            Assert.Equal("5 games imported, 3 download links updated.", _controller.TempData["Message"]);
        }

        [Fact]
        public async Task SyncGames_Failure_ReportsErrorAndStillRedirects()
        {
            _rawg.Setup(r => r.SynchronizeGamesFromApiAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new HttpRequestException("timeout"));

            var result = await _controller.SyncGames(CancellationToken.None);

            Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("RAWG sync failed. Check logs.", _controller.TempData["Error"]);
        }

        [Fact]
        public void Controller_IsRestrictedToAdmins()
        {
            var auth = typeof(DashboardController).GetCustomAttributes(typeof(AuthorizeAttribute), true)
                .Cast<AuthorizeAttribute>().Single();

            Assert.Equal("Admin", auth.Roles);
        }

        [Fact]
        public void SyncGames_IsRateLimited()
        {
            var method = typeof(DashboardController).GetMethod(nameof(DashboardController.SyncGames));
            var attribute = method!.GetCustomAttributes(typeof(EnableRateLimitingAttribute), true)
                .Cast<EnableRateLimitingAttribute>().Single();

            Assert.Equal(IndieVault.Extensions.RateLimitPolicies.RawgSync, attribute.PolicyName);
        }
    }
}
