-- IndieVault read-side stored procedures (MySQL).
-- Convention: every procedure returns a first result set with exactly one row,
-- (ResponseCode, ResponseMessage) mirroring HTTP status codes (200 success, 500 error),
-- followed by zero or more data result sets. The CATCH branch always returns the same
-- number and shape of result sets as the TRY branch (just empty), so client code can
-- always read every result set in order and only use the status to decide what it means.

-- ========================= Games =========================

DROP PROCEDURE IF EXISTS sp_GetGames;
CREATE PROCEDURE sp_GetGames(
    IN p_GameId INT,
    IN p_DeveloperId VARCHAR(450),
    IN p_ExternalApiId INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(200)) AS Title,
                CAST(NULL AS CHAR) AS Description, CAST(NULL AS DECIMAL(10,2)) AS Price,
                CAST(NULL AS DATETIME) AS ReleaseDate, CAST(NULL AS SIGNED) AS EngineId,
                CAST(NULL AS CHAR(500)) AS CoverImagePath, CAST(NULL AS CHAR(1000)) AS DownloadLink,
                CAST(NULL AS UNSIGNED) AS IsFeatured, CAST(NULL AS DATETIME) AS CreatedDate,
                CAST(NULL AS SIGNED) AS GenreId, CAST(NULL AS CHAR(450)) AS DeveloperId,
                CAST(NULL AS SIGNED) AS ExternalApiId, CAST(NULL AS CHAR(100)) AS ExternalApiSource,
                CAST(NULL AS UNSIGNED) AS IsFromExternalApi,
                CAST(NULL AS CHAR(100)) AS GenreName, CAST(NULL AS CHAR(100)) AS EngineName,
                CAST(NULL AS CHAR(256)) AS DeveloperName
            WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Games retrieved successfully.' AS ResponseMessage;

        SELECT g.Id, g.Title, g.Description, g.Price, g.ReleaseDate, g.EngineId,
            g.CoverImagePath, g.DownloadLink, g.IsFeatured, g.CreatedDate, g.GenreId,
            g.DeveloperId, g.ExternalApiId, g.ExternalApiSource, g.IsFromExternalApi,
            gen.Name AS GenreName, e.Name AS EngineName, u.UserName AS DeveloperName
        FROM Games g
        LEFT JOIN Genres gen ON g.GenreId = gen.Id
        LEFT JOIN Engines e ON g.EngineId = e.Id
        LEFT JOIN AspNetUsers u ON g.DeveloperId = u.Id
        WHERE (p_GameId IS NULL OR g.Id = p_GameId)
            AND (p_DeveloperId IS NULL OR g.DeveloperId = p_DeveloperId)
            AND (p_ExternalApiId IS NULL OR g.ExternalApiId = p_ExternalApiId)
        ORDER BY g.CreatedDate DESC;
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetGameCount;
CREATE PROCEDURE sp_GetGameCount(
    IN p_DeveloperId VARCHAR(450),
    IN p_GenreId INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Total WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Game count retrieved successfully.' AS ResponseMessage;

        SELECT COUNT(*) AS Total
        FROM Games g
        WHERE (p_DeveloperId IS NULL OR g.DeveloperId = p_DeveloperId)
            AND (p_GenreId IS NULL OR g.GenreId = p_GenreId);
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GameExistsByTitleOrExternalId;
CREATE PROCEDURE sp_GameExistsByTitleOrExternalId(
    IN p_Title VARCHAR(200),
    IN p_ExternalApiId INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Total WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Lookup completed successfully.' AS ResponseMessage;

        SELECT COUNT(*) AS Total
        FROM Games g
        WHERE g.Title = p_Title OR g.ExternalApiId = p_ExternalApiId;
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetGameWithPlatformsAndTags;
CREATE PROCEDURE sp_GetGameWithPlatformsAndTags(
    IN p_GameId INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(200)) AS Title,
                CAST(NULL AS CHAR) AS Description, CAST(NULL AS DECIMAL(10,2)) AS Price,
                CAST(NULL AS DATETIME) AS ReleaseDate, CAST(NULL AS SIGNED) AS EngineId,
                CAST(NULL AS CHAR(500)) AS CoverImagePath, CAST(NULL AS CHAR(1000)) AS DownloadLink,
                CAST(NULL AS UNSIGNED) AS IsFeatured, CAST(NULL AS DATETIME) AS CreatedDate,
                CAST(NULL AS SIGNED) AS GenreId, CAST(NULL AS CHAR(450)) AS DeveloperId,
                CAST(NULL AS SIGNED) AS ExternalApiId, CAST(NULL AS CHAR(100)) AS ExternalApiSource,
                CAST(NULL AS UNSIGNED) AS IsFromExternalApi
            WHERE 1 = 0;
            SELECT CAST(NULL AS SIGNED) AS GameId, CAST(NULL AS SIGNED) AS PlatformId WHERE 1 = 0;
            SELECT CAST(NULL AS SIGNED) AS GameId, CAST(NULL AS SIGNED) AS TagId WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Game retrieved successfully.' AS ResponseMessage;

        SELECT g.Id, g.Title, g.Description, g.Price, g.ReleaseDate, g.EngineId,
            g.CoverImagePath, g.DownloadLink, g.IsFeatured, g.CreatedDate, g.GenreId,
            g.DeveloperId, g.ExternalApiId, g.ExternalApiSource, g.IsFromExternalApi
        FROM Games g
        WHERE g.Id = p_GameId;

        SELECT gp.GameId, gp.PlatformId FROM GamePlatforms gp WHERE gp.GameId = p_GameId;

        SELECT gt.GameId, gt.TagId FROM GameTags gt WHERE gt.GameId = p_GameId;
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetGameDetails;
CREATE PROCEDURE sp_GetGameDetails(
    IN p_GameId INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(200)) AS Title,
                CAST(NULL AS CHAR) AS Description, CAST(NULL AS DECIMAL(10,2)) AS Price,
                CAST(NULL AS DATETIME) AS ReleaseDate, CAST(NULL AS CHAR(500)) AS CoverImagePath,
                CAST(NULL AS CHAR(1000)) AS DownloadLink, CAST(NULL AS CHAR(450)) AS DeveloperId,
                CAST(NULL AS CHAR(256)) AS DeveloperName, CAST(NULL AS CHAR(100)) AS GenreName,
                CAST(NULL AS CHAR(100)) AS EngineName, CAST(NULL AS UNSIGNED) AS IsFromExternalApi
            WHERE 1 = 0;
            SELECT CAST(NULL AS CHAR(100)) AS PlatformName WHERE 1 = 0;
            SELECT CAST(NULL AS CHAR(100)) AS TagName WHERE 1 = 0;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(500)) AS ImagePath WHERE 1 = 0;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(450)) AS UserId,
                CAST(NULL AS CHAR(256)) AS ReviewerName, CAST(NULL AS SIGNED) AS Rating,
                CAST(NULL AS CHAR(2000)) AS Comment, CAST(NULL AS DATETIME) AS ReviewDate
            WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Game details retrieved successfully.' AS ResponseMessage;

        SELECT g.Id, g.Title, g.Description, g.Price, g.ReleaseDate, g.CoverImagePath,
            g.DownloadLink, g.DeveloperId, u.UserName AS DeveloperName,
            gen.Name AS GenreName, e.Name AS EngineName, g.IsFromExternalApi
        FROM Games g
        LEFT JOIN AspNetUsers u ON g.DeveloperId = u.Id
        LEFT JOIN Genres gen ON g.GenreId = gen.Id
        LEFT JOIN Engines e ON g.EngineId = e.Id
        WHERE g.Id = p_GameId;

        SELECT p.Name AS PlatformName
        FROM GamePlatforms gp
        INNER JOIN Platforms p ON gp.PlatformId = p.Id
        WHERE gp.GameId = p_GameId
        ORDER BY p.Name;

        SELECT t.Name AS TagName
        FROM GameTags gt
        INNER JOIN Tags t ON gt.TagId = t.Id
        WHERE gt.GameId = p_GameId
        ORDER BY t.Name;

        SELECT s.Id, s.ImagePath
        FROM Screenshots s
        WHERE s.GameId = p_GameId
        ORDER BY s.Id;

        SELECT r.Id, r.UserId, u2.UserName AS ReviewerName, r.Rating, r.Comment, r.ReviewDate
        FROM Reviews r
        LEFT JOIN AspNetUsers u2 ON r.UserId = u2.Id
        WHERE r.GameId = p_GameId
        ORDER BY r.ReviewDate DESC;
    END BLOCK;
END;

-- ========================= Genres / Engines / Platforms / Tags =========================

DROP PROCEDURE IF EXISTS sp_GetGenres;
CREATE PROCEDURE sp_GetGenres(
    IN p_GenreId INT,
    IN p_Name VARCHAR(100)
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(100)) AS Name WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Genres retrieved successfully.' AS ResponseMessage;

        SELECT Id, Name FROM Genres
        WHERE (p_GenreId IS NULL OR Id = p_GenreId)
            AND (p_Name IS NULL OR Name = p_Name)
        ORDER BY Name;
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetEngines;
CREATE PROCEDURE sp_GetEngines(
    IN p_EngineId INT,
    IN p_Name VARCHAR(100)
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(100)) AS Name WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Engines retrieved successfully.' AS ResponseMessage;

        SELECT Id, Name FROM Engines
        WHERE (p_EngineId IS NULL OR Id = p_EngineId)
            AND (p_Name IS NULL OR Name = p_Name)
        ORDER BY Name;
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetPlatforms;
CREATE PROCEDURE sp_GetPlatforms(
    IN p_PlatformId INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(100)) AS Name WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Platforms retrieved successfully.' AS ResponseMessage;

        SELECT Id, Name FROM Platforms
        WHERE (p_PlatformId IS NULL OR Id = p_PlatformId)
        ORDER BY Name;
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetTags;
CREATE PROCEDURE sp_GetTags(
    IN p_TagId INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(100)) AS Name WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Tags retrieved successfully.' AS ResponseMessage;

        SELECT Id, Name FROM Tags
        WHERE (p_TagId IS NULL OR Id = p_TagId)
        ORDER BY Name;
    END BLOCK;
END;

-- ========================= Reviews =========================

DROP PROCEDURE IF EXISTS sp_GetReviews;
CREATE PROCEDURE sp_GetReviews(
    IN p_ReviewId INT,
    IN p_GameId INT,
    IN p_UserId VARCHAR(450)
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS SIGNED) AS Rating,
                CAST(NULL AS CHAR(2000)) AS Comment, CAST(NULL AS DATETIME) AS ReviewDate,
                CAST(NULL AS SIGNED) AS GameId, CAST(NULL AS CHAR(450)) AS UserId
            WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Reviews retrieved successfully.' AS ResponseMessage;

        SELECT Id, Rating, Comment, ReviewDate, GameId, UserId FROM Reviews
        WHERE (p_ReviewId IS NULL OR Id = p_ReviewId)
            AND (p_GameId IS NULL OR GameId = p_GameId)
            AND (p_UserId IS NULL OR UserId = p_UserId)
        ORDER BY ReviewDate DESC;
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetReviewCount;
CREATE PROCEDURE sp_GetReviewCount(
    IN p_GameId INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Total WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Review count retrieved successfully.' AS ResponseMessage;

        SELECT COUNT(*) AS Total FROM Reviews
        WHERE (p_GameId IS NULL OR GameId = p_GameId);
    END BLOCK;
END;

-- ========================= Wishlists =========================

DROP PROCEDURE IF EXISTS sp_GetWishlists;
CREATE PROCEDURE sp_GetWishlists(
    IN p_WishlistId INT,
    IN p_UserId VARCHAR(450),
    IN p_GameId INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS DATETIME) AS CreatedDate,
                CAST(NULL AS SIGNED) AS GameId, CAST(NULL AS CHAR(450)) AS UserId,
                CAST(NULL AS CHAR(200)) AS GameTitle, CAST(NULL AS CHAR(500)) AS GameCoverImagePath,
                CAST(NULL AS DECIMAL(10,2)) AS GamePrice, CAST(NULL AS SIGNED) AS GameGenreId,
                CAST(NULL AS CHAR(100)) AS GenreName
            WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Wishlist entries retrieved successfully.' AS ResponseMessage;

        -- The game and genre columns let the repository fill Wishlist.Game (and Game.Genre)
        SELECT w.Id, w.CreatedDate, w.GameId, w.UserId,
            g.Title AS GameTitle, g.CoverImagePath AS GameCoverImagePath,
            g.Price AS GamePrice, g.GenreId AS GameGenreId, gen.Name AS GenreName
        FROM Wishlists w
        LEFT JOIN Games g ON w.GameId = g.Id
        LEFT JOIN Genres gen ON g.GenreId = gen.Id
        WHERE (p_WishlistId IS NULL OR w.Id = p_WishlistId)
            AND (p_UserId IS NULL OR w.UserId = p_UserId)
            AND (p_GameId IS NULL OR w.GameId = p_GameId)
        ORDER BY w.CreatedDate DESC;
    END BLOCK;
END;

-- ========================= Download history =========================

DROP PROCEDURE IF EXISTS sp_GetDownloadHistories;
CREATE PROCEDURE sp_GetDownloadHistories(
    IN p_DownloadHistoryId INT,
    IN p_UserId VARCHAR(450)
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS DATETIME) AS DownloadDate,
                CAST(NULL AS SIGNED) AS GameId, CAST(NULL AS CHAR(450)) AS UserId,
                CAST(NULL AS CHAR(200)) AS GameTitle
            WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Download history retrieved successfully.' AS ResponseMessage;

        -- GameTitle lets the repository fill DownloadHistory.Game
        SELECT d.Id, d.DownloadDate, d.GameId, d.UserId, g.Title AS GameTitle
        FROM DownloadHistories d
        LEFT JOIN Games g ON d.GameId = g.Id
        WHERE (p_DownloadHistoryId IS NULL OR d.Id = p_DownloadHistoryId)
            AND (p_UserId IS NULL OR d.UserId = p_UserId)
        ORDER BY d.DownloadDate DESC;
    END BLOCK;
END;

-- ========================= Screenshots =========================

DROP PROCEDURE IF EXISTS sp_GetScreenshots;
CREATE PROCEDURE sp_GetScreenshots(
    IN p_ScreenshotId INT,
    IN p_GameId INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(500)) AS ImagePath,
                CAST(NULL AS SIGNED) AS GameId
            WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Screenshots retrieved successfully.' AS ResponseMessage;

        SELECT Id, ImagePath, GameId FROM Screenshots
        WHERE (p_ScreenshotId IS NULL OR Id = p_ScreenshotId)
            AND (p_GameId IS NULL OR GameId = p_GameId)
        ORDER BY Id;
    END BLOCK;
END;

-- ========================= Admin statistics =========================

DROP PROCEDURE IF EXISTS sp_GetMostWishlistedGame;
CREATE PROCEDURE sp_GetMostWishlistedGame()
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS CHAR(200)) AS Title, CAST(NULL AS SIGNED) AS WishlistCount WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Most wishlisted game retrieved successfully.' AS ResponseMessage;

        SELECT g.Title, COUNT(*) AS WishlistCount
        FROM Wishlists w
        INNER JOIN Games g ON w.GameId = g.Id
        GROUP BY g.Id, g.Title
        ORDER BY WishlistCount DESC
        LIMIT 1;
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetUsersByRole;
CREATE PROCEDURE sp_GetUsersByRole()
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS CHAR(256)) AS RoleName, CAST(NULL AS SIGNED) AS UserCount WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'User counts by role retrieved successfully.' AS ResponseMessage;

        SELECT r.Name AS RoleName, COUNT(ur.UserId) AS UserCount
        FROM AspNetRoles r
        INNER JOIN AspNetUserRoles ur ON r.Id = ur.RoleId
        INNER JOIN AspNetUsers u ON ur.UserId = u.Id
        GROUP BY r.Id, r.Name;
    END BLOCK;
END;

-- ========================= Game browsing =========================

DROP PROCEDURE IF EXISTS sp_GetFeaturedGames;
CREATE PROCEDURE sp_GetFeaturedGames()
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS CHAR(200)) AS Title, CAST(NULL AS CHAR(500)) AS CoverImagePath,
                CAST(NULL AS CHAR(100)) AS GenreName, CAST(NULL AS DECIMAL(10,2)) AS Price,
                CAST(NULL AS DECIMAL(10,2)) AS AverageRating, CAST(NULL AS SIGNED) AS Id,
                CAST(NULL AS CHAR(256)) AS Developer
            WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Featured games retrieved successfully.' AS ResponseMessage;

        SELECT g.Title, g.CoverImagePath, gen.Name AS GenreName, g.Price,
            COALESCE(AVG(re.Rating), 0) AS AverageRating, g.Id,
            (SELECT u.UserName FROM AspNetUsers u WHERE u.Id = g.DeveloperId) AS Developer
        FROM Games g
        LEFT JOIN Genres gen ON g.GenreId = gen.Id
        LEFT JOIN Reviews re ON g.Id = re.GameId
        WHERE g.IsFeatured = TRUE
        GROUP BY g.Id, g.Title, g.CoverImagePath, gen.Name, g.Price, g.DeveloperId;
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetPagedGames;
CREATE PROCEDURE sp_GetPagedGames(
    IN p_GenreId INT,
    IN p_MinPrice DECIMAL(10,2),
    IN p_MaxPrice DECIMAL(10,2),
    IN p_SearchTerm VARCHAR(200),
    IN p_PlatformIdsCsv VARCHAR(500),
    IN p_SortBy VARCHAR(20),
    IN p_PageSize INT,
    IN p_Offset INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS CHAR(200)) AS Title, CAST(NULL AS DECIMAL(10,2)) AS Price,
                CAST(NULL AS DATETIME) AS ReleaseDate, CAST(NULL AS CHAR(100)) AS GenreName,
                CAST(NULL AS DECIMAL(10,2)) AS AverageRatings, CAST(NULL AS SIGNED) AS Id,
                CAST(NULL AS CHAR(500)) AS CoverImagePath, CAST(NULL AS CHAR(256)) AS Developer
            WHERE 1 = 0;
            SELECT CAST(NULL AS SIGNED) AS Total WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Games retrieved successfully.' AS ResponseMessage;

        SELECT g.Title, g.Price, g.ReleaseDate, gen.Name AS GenreName,
            COALESCE(AVG(re.Rating), 0) AS AverageRatings, g.Id, g.CoverImagePath,
            (SELECT u.UserName FROM AspNetUsers u WHERE u.Id = g.DeveloperId) AS Developer
        FROM Games g
        LEFT JOIN Genres gen ON g.GenreId = gen.Id
        LEFT JOIN Reviews re ON g.Id = re.GameId
        WHERE (p_GenreId IS NULL OR g.GenreId = p_GenreId)
            AND (p_MinPrice IS NULL OR g.Price >= p_MinPrice)
            AND (p_MaxPrice IS NULL OR g.Price <= p_MaxPrice)
            AND (p_SearchTerm IS NULL OR g.Title LIKE CONCAT('%', p_SearchTerm, '%'))
            AND (p_PlatformIdsCsv IS NULL OR EXISTS (
                SELECT 1 FROM GamePlatforms gp
                WHERE gp.GameId = g.Id AND FIND_IN_SET(gp.PlatformId, p_PlatformIdsCsv) > 0
            ))
        GROUP BY g.Id, g.Title, g.Price, g.ReleaseDate, gen.Name, g.DeveloperId, g.CoverImagePath
        ORDER BY
            CASE WHEN p_SortBy = 'Rating' THEN COALESCE(AVG(re.Rating), 0) END DESC,
            CASE WHEN p_SortBy = 'PriceDesc' THEN g.Price END DESC,
            CASE WHEN p_SortBy = 'PriceAsc' THEN g.Price END ASC,
            CASE WHEN p_SortBy = 'Newest' THEN g.ReleaseDate END DESC,
            g.Title ASC
        LIMIT p_PageSize OFFSET p_Offset;

        SELECT COUNT(DISTINCT g.Id) AS Total
        FROM Games g
        WHERE (p_GenreId IS NULL OR g.GenreId = p_GenreId)
            AND (p_MinPrice IS NULL OR g.Price >= p_MinPrice)
            AND (p_MaxPrice IS NULL OR g.Price <= p_MaxPrice)
            AND (p_SearchTerm IS NULL OR g.Title LIKE CONCAT('%', p_SearchTerm, '%'))
            AND (p_PlatformIdsCsv IS NULL OR EXISTS (
                SELECT 1 FROM GamePlatforms gp
                WHERE gp.GameId = g.Id AND FIND_IN_SET(gp.PlatformId, p_PlatformIdsCsv) > 0
            ));
    END BLOCK;
END;

-- ========================= Recommendations =========================

DROP PROCEDURE IF EXISTS sp_GetKnownGameIds;
CREATE PROCEDURE sp_GetKnownGameIds(
    IN p_UserId VARCHAR(450)
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS GameId WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Known games retrieved successfully.' AS ResponseMessage;

        SELECT GameId FROM (
            SELECT GameId FROM Wishlists WHERE UserId = p_UserId
            UNION
            SELECT GameId FROM DownloadHistories WHERE UserId = p_UserId
            UNION
            SELECT GameId FROM Reviews WHERE UserId = p_UserId
        ) AS known;
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetLikedGames;
CREATE PROCEDURE sp_GetLikedGames(
    IN p_UserId VARCHAR(450)
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(100)) AS GenreName WHERE 1 = 0;
            SELECT CAST(NULL AS SIGNED) AS GameId, CAST(NULL AS CHAR(100)) AS TagName WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Liked games retrieved successfully.' AS ResponseMessage;

        SELECT DISTINCT g.Id, gen.Name AS GenreName
        FROM Games g
        LEFT JOIN Genres gen ON g.GenreId = gen.Id
        WHERE g.Id IN (
            SELECT GameId FROM Wishlists WHERE UserId = p_UserId
            UNION
            SELECT GameId FROM DownloadHistories WHERE UserId = p_UserId
            UNION
            SELECT GameId FROM Reviews WHERE UserId = p_UserId AND Rating >= 4
        );

        SELECT gt.GameId, t.Name AS TagName
        FROM GameTags gt
        INNER JOIN Tags t ON gt.TagId = t.Id
        WHERE gt.GameId IN (
            SELECT GameId FROM Wishlists WHERE UserId = p_UserId
            UNION
            SELECT GameId FROM DownloadHistories WHERE UserId = p_UserId
            UNION
            SELECT GameId FROM Reviews WHERE UserId = p_UserId AND Rating >= 4
        );
    END BLOCK;
END;

DROP PROCEDURE IF EXISTS sp_GetCandidateGames;
CREATE PROCEDURE sp_GetCandidateGames(
    IN p_ExcludedGameIdsCsv VARCHAR(2000),
    IN p_MaxCount INT
)
BEGIN
    DECLARE v_ErrorMessage TEXT;

    BLOCK: BEGIN
        DECLARE EXIT HANDLER FOR SQLEXCEPTION
        BEGIN
            GET DIAGNOSTICS CONDITION 1 v_ErrorMessage = MESSAGE_TEXT;
            SELECT 500 AS ResponseCode, v_ErrorMessage AS ResponseMessage;
            SELECT CAST(NULL AS SIGNED) AS Id, CAST(NULL AS CHAR(200)) AS Title,
                CAST(NULL AS CHAR) AS Description, CAST(NULL AS DECIMAL(10,2)) AS Price,
                CAST(NULL AS DATETIME) AS ReleaseDate, CAST(NULL AS CHAR(500)) AS CoverImagePath,
                CAST(NULL AS CHAR(256)) AS Developer, CAST(NULL AS CHAR(100)) AS GenreName,
                CAST(NULL AS DECIMAL(10,2)) AS AverageRating
            WHERE 1 = 0;
            SELECT CAST(NULL AS SIGNED) AS GameId, CAST(NULL AS CHAR(100)) AS TagName WHERE 1 = 0;
        END;

        SELECT 200 AS ResponseCode, 'Candidate games retrieved successfully.' AS ResponseMessage;

        SELECT g.Id, g.Title, g.Description, g.Price, g.ReleaseDate, g.CoverImagePath,
            (SELECT u.UserName FROM AspNetUsers u WHERE u.Id = g.DeveloperId) AS Developer,
            gen.Name AS GenreName, COALESCE(AVG(re.Rating), 0) AS AverageRating
        FROM Games g
        LEFT JOIN Genres gen ON g.GenreId = gen.Id
        LEFT JOIN Reviews re ON g.Id = re.GameId
        WHERE p_ExcludedGameIdsCsv IS NULL OR FIND_IN_SET(g.Id, p_ExcludedGameIdsCsv) = 0
        GROUP BY g.Id, g.Title, g.Description, g.Price, g.ReleaseDate, g.CoverImagePath, g.DeveloperId, gen.Name
        ORDER BY g.CreatedDate DESC, g.Id DESC
        LIMIT p_MaxCount;

        SELECT gt.GameId, t.Name AS TagName
        FROM GameTags gt
        INNER JOIN Tags t ON gt.TagId = t.Id
        -- MySQL does not allow LIMIT directly inside IN (...), so the limited list is wrapped in a derived table
        WHERE gt.GameId IN (
            SELECT picked.Id FROM (
                SELECT g.Id FROM Games g
                WHERE p_ExcludedGameIdsCsv IS NULL OR FIND_IN_SET(g.Id, p_ExcludedGameIdsCsv) = 0
                ORDER BY g.CreatedDate DESC, g.Id DESC
                LIMIT p_MaxCount
            ) AS picked
        );
    END BLOCK;
END;
