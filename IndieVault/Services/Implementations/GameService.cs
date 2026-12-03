using IndieVault.Caching;
using IndieVault.DTOs;
using IndieVault.Helpers;
using IndieVault.Models;
using IndieVault.Repositories.Interfaces;
using IndieVault.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;

namespace IndieVault.Services.Implementations
{
    public class GameService : IGameService
    {
        private readonly IWebHostEnvironment _environment; // For handling file uploads and accessing web root path
        private readonly UserManager<ApplicationUser> _userManager; // For accessing user information and managing user-related operations
        private readonly IEngineRepository _engineRepository;
        private readonly IGenreRepository _genreRepository;
        private readonly IPlatformRepository _platformRepository;
        private readonly ITagRepository _tagRepository;
        private readonly IGameRepository _gameRepository;
        private readonly IScreenshotRepository _screenshotRepository; // Repository for managing screenshots
        private readonly IWishlistRepository _wishlistRepository; // Repository for managing wishlists
        private readonly IReviewRepository _reviewRepository; // Repository for managing reviews
        private readonly ILogger<GameService> _logger;
        private readonly IMemoryCache _memoryCache;

        public GameService
            (IWebHostEnvironment environment, UserManager<ApplicationUser> userManager, IEngineRepository engineRepository,
            IGenreRepository genreRepository, IPlatformRepository platformRepository, ITagRepository tagRepository,
            IGameRepository gameRepository, IScreenshotRepository screenshotRepository, IWishlistRepository wishlistRepository,
            IReviewRepository reviewRepository, ILogger<GameService> logger, IMemoryCache memoryCache)
        {
            _environment = environment;
            _userManager = userManager;
            _engineRepository = engineRepository;
            _genreRepository = genreRepository;
            _platformRepository = platformRepository;
            _tagRepository = tagRepository;
            _gameRepository = gameRepository;
            _screenshotRepository = screenshotRepository;   
            _wishlistRepository = wishlistRepository;
            _reviewRepository = reviewRepository;
            _logger = logger;
            _memoryCache = memoryCache;
        }

        // This method retrieves the necessary data for populating the game upload/edit form, such as genres, engines, platforms, and tags.
        public async Task<GameFormDataDto> GetFormDataAsync(CancellationToken cancellationToken = default)
        {
            // The lookups rarely change, so they are cached. The cache is cleared when an admin adds or deletes a genre.
            if (_memoryCache.TryGetValue(CacheKeys.GameFormData, out GameFormDataDto? cachedFormData) && cachedFormData != null)
            {
                _logger.LogInformation("Game form data retrieved from cache");
                return cachedFormData;
            }

            // Retrieve all genres, engines, platforms, and tags from the database using the respective repositories
            _logger.LogInformation("Retrieving game form data (genres, engines, platforms, tags)");

            var genreEntities = await _genreRepository.GetAllAsync(cancellationToken);
            var engineEntities = await _engineRepository.GetAllAsync(cancellationToken);
            var platformEntities = await _platformRepository.GetAllAsync(cancellationToken);
            var tagEntities = await _tagRepository.GetAllAsync(cancellationToken);

            // Map the retrieved entities to LookupDto objects, which contain only the Id and Name properties needed for dropdowns in the form
            var genres = genreEntities.Select(g => new LookupDto { Id = g.Id, Name = g.Name }).ToList();
            var engines = engineEntities.Select(e => new LookupDto { Id = e.Id, Name = e.Name }).ToList();
            var platforms = platformEntities.Select(p => new LookupDto { Id = p.Id, Name = p.Name }).ToList();
            var tags = tagEntities.Select(t => new LookupDto { Id = t.Id, Name = t.Name }).ToList();

            _logger.LogInformation("Form data retrieved: {GenreCount} genres, {EngineCount} engines, {PlatformCount} platforms, {TagCount} tags", genres.Count, engines.Count, platforms.Count, tags.Count);

            // Return a GameFormDataDto containing the lists of genres, engines, platforms, and tags to be used in the game upload/edit form
            var formData = new GameFormDataDto
            {
                Genres = genres,
                Engines = engines,
                Platforms = platforms,
                Tags = tags
            };

            _memoryCache.Set(CacheKeys.GameFormData, formData, CacheKeys.LookupDuration);
            return formData;
        }
        public async Task UploadGameAsync(GameUploadDto uploadDto, string userId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Uploading new game for developer {UserId}. Title: {Title}", userId, uploadDto.Title);

            // 1. Create a new Game entity and populate its properties with the data from the GameUploadDto
            var game = new Game
            {
                Title = uploadDto.Title,
                Description = uploadDto.Description,
                DownloadLink = uploadDto.DownloadLink,
                Price = uploadDto.Price,
                ReleaseDate = uploadDto.ReleaseDate,
                GenreId = uploadDto.SelectedGenreId,
                EngineId = uploadDto.SelectedEngineId,
                DeveloperId = userId,
                CreatedDate = DateTime.UtcNow,
                CoverImagePath = "", // This will be set after handling the file upload
                GamePlatforms = uploadDto.SelectedPlatforms?.Select(p => new GamePlatform { PlatformId = Convert.ToInt32(p) }).ToList() ?? new List<GamePlatform>(),
                GameTags = uploadDto.SelectedTags?.Select(t => new GameTag { TagId = Convert.ToInt32(t) }).ToList() ?? new List<GameTag>()
            };
            await _gameRepository.CreateAsync(game, cancellationToken); // Save the game to the database to generate an ID for file storage
            _logger.LogInformation("Game created with ID {GameId}", game.Id);

            try
            {
                await SaveGameFilesAsync(game, uploadDto, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                // The upload was cancelled half-way: remove the game row and any files already saved
                await RemoveIncompleteUploadAsync(game);
                throw;
            }
        }

        private async Task RemoveIncompleteUploadAsync(Game game)
        {
            try
            {
                var gameFolder = Path.Combine(_environment.WebRootPath, "images", "games", game.Id.ToString());
                if (Directory.Exists(gameFolder))
                {
                    Directory.Delete(gameFolder, true);
                }

                // The request is already cancelled, so the cleanup must not use its token
                await _gameRepository.DeleteAsync(game.Id, CancellationToken.None);
                _logger.LogInformation("Removed incomplete upload for game {GameId}", game.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to clean up incomplete upload for game {GameId}", game.Id);
            }
        }

        private async Task SaveGameFilesAsync(Game game, GameUploadDto uploadDto, CancellationToken cancellationToken)
        {
            // Handle file uploads (cover image)

            // Creating id specific folder: wwwroot/images/games/{id}
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "images", "games", game.Id.ToString());
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
                _logger.LogInformation("Created directory for game images: {Directory}", uploadsFolder);
            }

            if (uploadDto.CoverImage != null)
            {
                try
                {


                    // Save the cover image to the server
                    var coverExtension = Path.GetExtension(uploadDto.CoverImage.FileName); // Get the file extension to preserve it
                    var coverName = $"cover{coverExtension}";
                    var coverPath = Path.Combine(uploadsFolder, coverName);
                    using (var fileStream = new FileStream(coverPath, FileMode.Create)) // Save the file to the server
                    {
                        await uploadDto.CoverImage.CopyToAsync(fileStream, cancellationToken);
                    }
                    // Set the cover image path relative to wwwroot for later retrieval
                    game.CoverImagePath = $"/images/games/{game.Id}/{coverName}";
                    _logger.LogInformation("Cover image saved for game {GameId}: {Path}", game.Id, game.CoverImagePath);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to save cover image for game {GameId}", game.Id);
                    throw; // Re-throw because game creation would be incomplete
                }
            }

            // Handle file uploads (screenshots)
            if (uploadDto.Screenshots != null && uploadDto.Screenshots.Any())
            {
                var screenshotList = new List<Screenshot>();
                int count = 1; // Start from 1 for naming screenshots

                foreach (var file in uploadDto.Screenshots)
                {
                    try
                    {
                        var sExtension = Path.GetExtension(file.FileName);
                        var sName = $"screen_{count++}{sExtension}";
                        var sPath = Path.Combine(uploadsFolder, sName);

                        using (var stream = new FileStream(sPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream, cancellationToken);
                        }
                        // Add the screenshot path to the database
                        screenshotList.Add(new Screenshot
                        {
                            ImagePath = $"/images/games/{game.Id}/{sName}",
                            GameId = game.Id
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to save screenshot for game {GameId}", game.Id);
                        throw;
                    }
                }
                await _screenshotRepository.AddScreenshotsAsync(screenshotList, cancellationToken);
                _logger.LogInformation("Added {Count} screenshots for game {GameId}", screenshotList.Count, game.Id);
            }
            // 6. Save changes again to update CoverPath and add Screenshots
            await _gameRepository.UpdateAsync(game, cancellationToken);
            _logger.LogInformation("Game upload completed for game {GameId}", game.Id);

        }
        public async Task<List<MyGameDto>> GetMyGamesAsync(string userId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Fetching games for developer {UserId}", userId);
            // Retrieve all games developed by the current user using the game repository
            var games = await _gameRepository.GetGamesByDevIdAsync(userId, cancellationToken);
            _logger.LogInformation("Found {Count} games for developer {UserId}", games.Count, userId);

            // Map the retrieved Game entities to MyGameDto objects, which contain only the necessary properties for displaying in the "My Games" section
            return games.Select(g => new MyGameDto
            {
                Id = g.Id,
                Title = g.Title,
                Price = g.Price,
                ReleaseDate = g.ReleaseDate,
                CoverImagePath = g.CoverImagePath,
                GenreName = g.Genre.Name,
                Engine = g.Engine.Name
            }).ToList();
        }
        public async Task DeleteGameAsync(int gameId, string userId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("User {UserId} attempting to delete game {GameId}", userId, gameId);
            // Retrieve the game from the database and ensure that it belongs to the current user before allowing deletion
            var game = await _gameRepository.GetGameIfOwnerAsync(gameId, userId, cancellationToken);
            if (game == null)
            {
                _logger.LogWarning("Delete failed: Game {GameId} not found or user {UserId} is not owner", gameId, userId);
                throw new InvalidOperationException("Game not found or access denied.");
            }
            // Delete associated screenshots from the server
            var gameFolder = Path.Combine(_environment.WebRootPath, "images", "games", gameId.ToString());
            if (Directory.Exists(gameFolder))
            {
                try
                {
                    Directory.Delete(gameFolder, true);
                    _logger.LogInformation("Deleted game folder {Folder}", gameFolder);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to delete game folder for game {GameId}", gameId);
                    // Continue to delete from DB even if folder deletion fails
                }
            }
            else
            {
                _logger.LogWarning("Game folder not found for deletion: {Folder}", gameFolder);
            }

            await _gameRepository.DeleteAsync(gameId, cancellationToken); // Delete the game from the database
            InvalidateGameCaches(gameId);
            _logger.LogInformation("Game {GameId} deleted successfully by user {UserId}", gameId, userId);
        }
        public async Task<GameEditDto> GetGameForEditAsync(int gameId, string userId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("User {UserId} retrieving game {GameId} for edit", userId, gameId);
            // Retrieve the game along with its related platforms and tags 
            var game = await _gameRepository.GetGameWithPlatformsAndTagsAsync(gameId, cancellationToken);

            // Ensure the game exists and belongs to the current user before allowing access to edit
            if (game == null)
            {
                _logger.LogWarning("Game {GameId} not found for edit by user {UserId}", gameId, userId);
                throw new InvalidOperationException("Game not found.");
            }
            if (game.DeveloperId != userId)
            {
                _logger.LogWarning("User {UserId} attempted to edit game {GameId} which belongs to developer {DeveloperId}", userId, gameId, game.DeveloperId);
                throw new UnauthorizedAccessException("You do not have permission to edit this game.");
            }

            _logger.LogInformation("Returning edit data for game {GameId}", gameId);
            // Map the Game entity to a GameEditDto
            return new GameEditDto
            {
                Id = game.Id,
                Title = game.Title,
                Description = game.Description,
                Price = game.Price,
                ReleaseDate = game.ReleaseDate,
                CoverImagePath = game.CoverImagePath,
                DownloadLink = game.DownloadLink,
                SelectedGenreId = game.GenreId,
                SelectedEngineId = game.EngineId,
                SelectedPlatformIds = game.GamePlatforms.Select(gp => gp.PlatformId).ToList(),
                SelectedTagIds = game.GameTags.Select(gt => gt.TagId).ToList()
            };
        }
        public async Task UpdateGameAsync(GameUpdateDto updateDto, string userId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("User {UserId} updating game {GameId}", userId, updateDto.Id);
            // Retrieve the game from the database.
            var game = await _gameRepository.GetGameWithPlatformsAndTagsAsync(updateDto.Id, cancellationToken);

            if (game == null)
            {
                _logger.LogWarning("Game {GameId} not found for update by user {UserId}", updateDto.Id, userId);
                throw new ArgumentException("Game not found.");
            }
            if (game.DeveloperId != userId)
            {
                _logger.LogWarning("User {UserId} attempted to update game {GameId} owned by {DeveloperId}", userId, updateDto.Id, game.DeveloperId);
                throw new UnauthorizedAccessException("You do not have permission to edit this game.");
            }

            // Update basic properties
            game.Title = updateDto.Title;
            game.Description = updateDto.Description;
            game.Price = updateDto.Price;
            game.ReleaseDate = updateDto.ReleaseDate;
            game.GenreId = updateDto.SelectedGenreId;
            game.EngineId = updateDto.SelectedEngineId;
            game.DownloadLink = updateDto.DownloadLink;
            // Update platforms
            game.GamePlatforms.Clear();
            if (updateDto.SelectedPlatforms != null)
            {
                foreach (var platform in updateDto.SelectedPlatforms)
                {
                    game.GamePlatforms.Add(new GamePlatform { PlatformId = Convert.ToInt32(platform) });
                }
            }
            // Update tags
            game.GameTags.Clear();
            if (updateDto.SelectedTags != null)
            {
                foreach (var tag in updateDto.SelectedTags)
                {
                    game.GameTags.Add(new GameTag { TagId = Convert.ToInt32(tag) });
                }
            }
            // Handle cover image update
            if (updateDto.CoverImage != null)
            {
                try
                {
                    var gameFolder = Path.Combine(_environment.WebRootPath, "images", "games", game.Id.ToString());
                    if (!Directory.Exists(gameFolder))
                    {
                        Directory.CreateDirectory(gameFolder);
                        _logger.LogInformation("Created directory for game images during update: {Folder}", gameFolder);
                    }
                    var coverExtension = Path.GetExtension(updateDto.CoverImage.FileName);
                    var coverName = $"cover{coverExtension}";
                    var coverPath = Path.Combine(gameFolder, coverName);
                    using (var stream = new FileStream(coverPath, FileMode.Create))
                    {
                        await updateDto.CoverImage.CopyToAsync(stream, cancellationToken);
                    }
                    game.CoverImagePath = $"/images/games/{game.Id}/{coverName}";
                    _logger.LogInformation("Updated cover image for game {GameId}", game.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to update cover image for game {GameId}", game.Id);
                    throw;
                }
            }
            // Handle Screenshot update
            if (updateDto.Screenshots != null && updateDto.Screenshots.Any())
            {
                try
                {
                    var gameFolder = Path.Combine(_environment.WebRootPath, "images", "games", game.Id.ToString());

                    // 1. Remove old screenshot records from DB
                    await _screenshotRepository.DeleteScreenshotsByGameIdAsync(game.Id, cancellationToken);
                    _logger.LogInformation("Deleted old screenshots records for game {GameId}", game.Id);

                    // 2. Physical Cleanup: Delete old files that aren't the cover
                    if (Directory.Exists(gameFolder))
                    {
                        var files = Directory.GetFiles(gameFolder, "screenshot_*");
                        foreach (var file in files)
                        {
                            System.IO.File.Delete(file);
                            _logger.LogInformation("Deleted old screenshot files for game {GameId}", game.Id);
                        }
                    }
                    else
                    {
                        Directory.CreateDirectory(gameFolder);
                    }

                    var screenshotList = new List<Screenshot>();

                    // 3. Save new files and add to DB
                    foreach (var file in updateDto.Screenshots)
                    {
                        // Generate a unique file name for each screenshot to avoid conflicts
                        var extension = Path.GetExtension(file.FileName);
                        var fileName = $"screenshot_{Guid.NewGuid()}{extension}";
                        var filePath = Path.Combine(gameFolder, fileName);

                        // Save the new screenshot to the server
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream, cancellationToken);
                        }

                        // Add new screenshot record to the database
                        screenshotList.Add(new Screenshot
                        {
                            GameId = game.Id,
                            ImagePath = $"/images/games/{game.Id}/{fileName}"
                        }); ;
                    }
                    // Add the new screenshot to the database using the repository
                    await _screenshotRepository.AddScreenshotsAsync(screenshotList, cancellationToken);
                    _logger.LogInformation("Added {Count} new screenshots for game {GameId}", screenshotList.Count, game.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to update screenshots for game {GameId}", game.Id);
                    throw;
                }
            }
            // Not UpdateAsync: the platform and tag links must be replaced, which needs the tracked rows
            await _gameRepository.UpdateWithPlatformsAndTagsAsync(game, cancellationToken);
            InvalidateGameCaches(game.Id);
            _logger.LogInformation("Game {GameId} updated successfully by user {UserId}", game.Id, userId);
        }

        // An edited or deleted game must not be served from the details cache or the home page carousel cache
        private void InvalidateGameCaches(int gameId)
        {
            _memoryCache.Remove(CacheKeys.GameDetails(gameId));
            _memoryCache.Remove(CacheKeys.FeaturedGames);
        }
        public async Task<GameDetailDto> GetGameDetailsAsync(int gameId, string userId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Fetching details for game {GameId}, user {UserId}", gameId, userId);

            // The game itself is the same for every visitor, so it is cached.
            // The cache is cleared when the game is edited, deleted or reviewed.
            var cacheKey = CacheKeys.GameDetails(gameId);
            if (!_memoryCache.TryGetValue(cacheKey, out GameDetailDto? details) || details == null)
            {
                // Retrieve the game along with all its related data using the game repository
                var game = await _gameRepository.GetGameWithDetailsAsync(gameId, cancellationToken);

                if (game == null)
                {
                    _logger.LogWarning("Game {GameId} not found when requesting details", gameId);
                    throw new ArgumentException("Game not found.");
                }

                details = MapToDetails(game);
                _memoryCache.Set(cacheKey, details, CacheKeys.GameDetailsDuration);
            }
            else
            {
                _logger.LogInformation("Details for game {GameId} retrieved from cache", gameId);
            }

            // The wishlist/review flags belong to the current user, so they are never cached.
            // They go on a copy: the cached object is shared by every request.
            return new GameDetailDto
            {
                GameId = details.GameId,
                Title = details.Title,
                Description = details.Description,
                DeveloperName = details.DeveloperName,
                DeveloperId = details.DeveloperId,
                Price = details.Price,
                ReleaseDate = details.ReleaseDate,
                GenreName = details.GenreName,
                EngineName = details.EngineName,
                PlatformNames = details.PlatformNames,
                CoverImagePath = details.CoverImagePath,
                DownloadLink = details.DownloadLink,
                IsFromExternalApi = details.IsFromExternalApi,
                Tags = details.Tags,
                Screenshots = details.Screenshots,
                Reviews = details.Reviews,
                HasWishlisted = await _wishlistRepository.WishlistExistsAsync(userId, gameId, cancellationToken),
                HasReviewed = await _reviewRepository.ReviewExistsAsync(userId, gameId, cancellationToken)
            };
        }

        private static GameDetailDto MapToDetails(Game game)
        {
            return new GameDetailDto
            {
                GameId = game.Id,
                Title = game.Title,
                Description = game.Description,
                DeveloperName = game.Developer.UserName!,
                DeveloperId = game.DeveloperId,
                Price = game.Price,
                ReleaseDate = game.ReleaseDate,
                GenreName = game.Genre.Name,
                EngineName = game.Engine.Name,
                PlatformNames = game.GamePlatforms.Select(gp => gp.Platform.Name).ToList(),
                CoverImagePath = game.CoverImagePath,
                // Empty when the stored link cannot be opened, so the page shows "Coming Soon" instead of a dead button
                DownloadLink = DownloadLinkHelper.Normalize(game.DownloadLink) ?? string.Empty,
                IsFromExternalApi = game.IsFromExternalApi,
                Tags = game.GameTags.Select(gt => gt.Tag.Name).ToList(),
                Screenshots = game.Screenshots.Select(s => new ScreenshotDto
                {
                    ImagePath = s.ImagePath
                }).ToList(),
                Reviews = game.Reviews.Select(r => new ReviewDto // Include reviewer name by accessing the User navigation property
                {
                    Id = r.Id,
                    UserId = r.UserId,
                    ReviewerName = r.User.UserName!,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    ReviewDate = r.ReviewDate
                }).ToList()
            };
        }

        public async Task<int> GetDevGameCountAsync(string userId, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Getting game count for developer {UserId}", userId);
            var count = await _gameRepository.GetGameCountByDevIdAsync(userId, cancellationToken);
            _logger.LogInformation("Developer {UserId} has {Count} games", userId, count);
            return count;
        }

        // /<summary>
        /// Creates a new game in the database using data from an external API (e.g., RAWG) represented by the RawgGameUploadDto.
        /// This method is used to import games from an external source and save them in the local database.
        /// /<summary>
        public async Task<bool> CreateGameFromApiAsync(RawgGameUploadDto dto, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Creating game from API data. Title: {Title}, ExternalApiSource: {Source}", dto.Title, dto.ExternalApiSource);
            try
            {
                // Create a new Game entity and populate its properties with data from the RawgGameUploadDto
                var game = new Game
                {
                    Title = dto.Title,
                    Description = dto.Description,
                    Price = dto.Price,
                    ReleaseDate = dto.ReleaseDate ?? DateTime.UtcNow,
                    GenreId = dto.GenreId,
                    EngineId = dto.EngineId,
                    DeveloperId = dto.DeveloperId,
                    CreatedDate = DateTime.UtcNow,
                    CoverImagePath = dto.CoverImagePath,
                    DownloadLink = dto.DownloadLink,
                    ExternalApiId = dto.ExternalApiId,
                    ExternalApiSource = dto.ExternalApiSource,
                    IsFromExternalApi = dto.IsFromExternalApi
                };
                await _gameRepository.CreateAsync(game, cancellationToken); // Save the new game to the database
                _logger.LogInformation("Successfully created game from API. GameId: {GameId}, Title: {Title}", game.Id, game.Title);
                return true; // Indicate that the game was successfully created
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Log the exception
                _logger.LogError(ex, "Error creating game from API: {Title}, ExternalApiId: {ExternalApiId}", dto.Title, dto.ExternalApiId);
                return false; // Indicate that there was an error creating the game
            }
        }
    }
}
