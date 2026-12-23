namespace DemoDeck.Helpers
{
    public static class WebAddressHelper
    {
        public static Uri? Parse(string address)
        {
            string trimmed = address.Trim();
            if (trimmed.Length == 0)
            {
                return null;
            }

            string absolute = trimmed.Contains("://") ? trimmed : $"https://{trimmed}";
            if (Uri.TryCreate(absolute, UriKind.Absolute, out Uri? uri) && IsWeb(uri))
            {
                return uri;
            }
            return null;
        }

        public static bool IsAllowed(string address, string startAddress, IReadOnlyCollection<string> allowedSites)
        {
            if (allowedSites.Count == 0)
            {
                return true;
            }

            if (Uri.TryCreate(address, UriKind.Absolute, out Uri? uri) == false || IsWeb(uri) == false)
            {
                return false;
            }

            return allowedSites.Append(startAddress).Any(site => IsSameSite(uri, site));
        }

        private static bool IsSameSite(Uri uri, string site)
        {
            Uri? siteUri = Parse(site);
            if (siteUri == null)
            {
                return false;
            }

            return uri.Host.Equals(siteUri.Host, StringComparison.OrdinalIgnoreCase)
                || uri.Host.EndsWith($".{siteUri.Host}", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsWeb(Uri uri)
        {
            return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
        }
    }
}
