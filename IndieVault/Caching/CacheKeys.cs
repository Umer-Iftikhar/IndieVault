namespace IndieVault.Caching
{
    // Every in-memory cache key and lifetime in one place, so reads and invalidations always agree.
    public static class CacheKeys
    {
        // Genres, engines, platforms and tags for the upload/edit forms
        public const string GameFormData = "games:form-data";

        // Genre and platform filters on the home page
        public const string GenreLookups = "lookups:genres";
        public const string PlatformLookups = "lookups:platforms";

        // Home page carousel
        public const string FeaturedGames = "games:featured";

        // Details page of one game (without the per-user wishlist/review flags)
        public static string GameDetails(int gameId) => $"games:details:{gameId}";

        public static readonly TimeSpan LookupDuration = TimeSpan.FromHours(1);
        public static readonly TimeSpan FeaturedGamesDuration = TimeSpan.FromMinutes(10);
        public static readonly TimeSpan GameDetailsDuration = TimeSpan.FromMinutes(10);
    }
}
