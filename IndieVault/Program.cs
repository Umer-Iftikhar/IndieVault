using IndieVault.Data;
using IndieVault.Extensions;
using IndieVault.Models;
using IndieVault.Repositories.Implementations;
using IndieVault.Repositories.Interfaces;
using IndieVault.Repositories.Read.Implementations;
using IndieVault.Repositories.Read.Interfaces;
using IndieVault.Repositories.Write.Implementations;
using IndieVault.Repositories.Write.Interfaces;
using IndieVault.Services.Implementations;
using IndieVault.Services.Implementations.ExternalApis;
using IndieVault.Services.Interfaces;
using IndieVault.Services.Interfaces.ExternalApis;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddSerilog((services, config) => config
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day));

    builder.Services.AddControllersWithViews();

    // Cache for AI recommendations and per-user rate limiting for the AI refresh action
    builder.Services.AddMemoryCache();
    builder.Services.AddAppRateLimiting();

    // Register services
    builder.Services.AddScoped<IGameService, GameService>();
    builder.Services.AddScoped<IGameBrowseService, GameBrowseService>();
    builder.Services.AddScoped<IReviewService, ReviewService>();
    builder.Services.AddScoped<IWishlistService, WishlistService>();
    builder.Services.AddScoped<IDownloadService, DownloadService>();
    builder.Services.AddScoped<IAdminService, AdminService>();
    builder.Services.AddScoped<IRecommendationService, RecommendationService>();

    builder.Services.AddHttpClient<IGitHubService, GitHubService>(httpClient =>
    {
        httpClient.BaseAddress = new Uri("https://api.github.com/");
        httpClient.DefaultRequestHeaders.Add("User-Agent", "IndieVault");
    });

    builder.Services.AddHttpClient<IRawgApiService, RawgApiService>(httpClient =>
    {
        httpClient.BaseAddress = new Uri("https://api.rawg.io/api/");
        httpClient.DefaultRequestHeaders.Add("User-Agent", "IndieVault");
    });

    builder.Services.AddHttpClient<IGeminiService, GeminiService>(httpClient =>
    {
        httpClient.BaseAddress = new Uri("https://generativelanguage.googleapis.com/v1beta/");
        // If Gemini is slow, give up and show rule-based recommendations instead
        httpClient.Timeout = TimeSpan.FromSeconds(20);
    });

    // Read side (Dapper + stored procedures)
    builder.Services.AddScoped<IGameReadRepository, GameReadRepository>();
    builder.Services.AddScoped<IGenreReadRepository, GenreReadRepository>();
    builder.Services.AddScoped<ITagReadRepository, TagReadRepository>();
    builder.Services.AddScoped<IPlatformReadRepository, PlatformReadRepository>();
    builder.Services.AddScoped<IEngineReadRepository, EngineReadRepository>();
    builder.Services.AddScoped<IScreenshotReadRepository, ScreenshotReadRepository>();
    builder.Services.AddScoped<IReviewReadRepository, ReviewReadRepository>();
    builder.Services.AddScoped<IWishlistReadRepository, WishlistReadRepository>();
    builder.Services.AddScoped<IDownloadReadRepository, DownloadReadRepository>();

    // Write side (EF Core)
    builder.Services.AddScoped<IGameWriteRepository, GameWriteRepository>();
    builder.Services.AddScoped<IGenreWriteRepository, GenreWriteRepository>();
    builder.Services.AddScoped<ITagWriteRepository, TagWriteRepository>();
    builder.Services.AddScoped<IPlatformWriteRepository, PlatformWriteRepository>();
    builder.Services.AddScoped<IEngineWriteRepository, EngineWriteRepository>();
    builder.Services.AddScoped<IScreenshotWriteRepository, ScreenshotWriteRepository>();
    builder.Services.AddScoped<IReviewWriteRepository, ReviewWriteRepository>();
    builder.Services.AddScoped<IWishlistWriteRepository, WishlistWriteRepository>();
    builder.Services.AddScoped<IDownloadWriteRepository, DownloadWriteRepository>();

    // Register repositories
    builder.Services.AddScoped<IGenreRepository, GenreRepository>();
    builder.Services.AddScoped<ITagRepository, TagRepository>();
    builder.Services.AddScoped<IPlatformRepository, PlatformRepository>();
    builder.Services.AddScoped<IEngineRepository, EngineRepository>();
    builder.Services.AddScoped<IGameRepository, GameRepository>();
    builder.Services.AddScoped<IScreenshotRepository, ScreenshotRepository>();
    builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
    builder.Services.AddScoped<IWishlistRepository, WishlistRepository>();
    builder.Services.AddScoped<IDownloadRepository, DownloadRepository>();
    builder.Services.AddScoped<IGameBrowseRepository, GameBrowseRepository>();
    builder.Services.AddScoped<IAdminStatisticsRepository, AdminStatisticsRepository>();
    builder.Services.AddScoped<IndieVault.Repositories.Interfaces.IRecommendationRepository,
        IndieVault.Repositories.Implementations.RecommendationRepository>();

    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

    var serverVersion = new MySqlServerVersion(new Version(8, 0, 31));

    builder.Services.AddDbContext<AppDbContext>
    (
        options => options.UseMySql(connectionString, serverVersion,
        mySqlOptions => mySqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
    );

    builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        // Password settings
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequiredUniqueChars = 1;
        options.User.RequireUniqueEmail = true;

        // Lockout settings
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    else
    {
        app.UseGlobalExceptionMiddleware();
        app.UseHsts();
    }

    // Re-execute rather than redirect: a missing page returns a real 404, not 302 then 200
    app.UseStatusCodePagesWithReExecute("/Error/{0}");

    if (app.Environment.IsDevelopment())
    {
        await DatabaseSeeder.SeedAsync(app.Services);
    }

    app.UseRouting();

    app.UseAuthentication();

    // After authentication so the logged-in user name is available in the logs
    app.UseRequestLoggingMiddleware();

    app.UseAuthorization();

    // After authentication so each signed-in user gets their own limit
    app.UseRateLimiter();

    app.MapStaticAssets();

    // Area controllers (Admin) need their own route; it must come before the default one
    app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
        .WithStaticAssets();

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
        .WithStaticAssets();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { } // lets the test projects reference Program
