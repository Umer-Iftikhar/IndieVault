namespace IndieVault.Helpers
{
    public static class DownloadLinkHelper
    {
        // Returns a link the browser can open (absolute http/https), or null when the stored value is unusable.
        // A link saved without a scheme ("store.steampowered.com/app/1") is treated as https.
        public static string? Normalize(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return null;
            }

            var candidate = url.Trim();
            if (!candidate.Contains("://", StringComparison.Ordinal))
            {
                candidate = "https://" + candidate;
            }

            if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
                || !uri.Host.Contains('.'))
            {
                return null;
            }

            return candidate;
        }

        // True when the link points at a specific game page, not just a store's home page
        // ("https://store.steampowered.com") or nothing at all.
        public static bool IsStorePage(string? url)
        {
            var normalized = Normalize(url);
            if (normalized == null)
            {
                return false;
            }

            var uri = new Uri(normalized);
            return uri.AbsolutePath.Trim('/').Length > 0;
        }
    }
}
