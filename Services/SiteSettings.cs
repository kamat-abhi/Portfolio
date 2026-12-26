namespace AbhishekKamat.Portfolio.Services;

/// <summary>
/// Public URL of the deployed site, read from <c>Site:Url</c> (appsettings.json) or the
/// <c>Site__Url</c> environment variable. Used for canonical links, Open Graph/Twitter URLs,
/// robots.txt, sitemap.xml and JSON-LD.
/// </summary>
public sealed class SiteSettings
{
    public const string FallbackUrl = "http://localhost:5080";

    /// <summary>Site origin without a trailing slash, e.g. <c>https://example.com</c>.</summary>
    public string Url { get; }

    /// <summary>Canonical home URL (always ends with a slash).</summary>
    public string CanonicalUrl => $"{Url}/";

    public string OgImageUrl => $"{Url}/og-image.png";

    public string SitemapUrl => $"{Url}/sitemap.xml";

    public SiteSettings(IConfiguration configuration)
    {
        var configured = configuration["Site:Url"];
        var value = string.IsNullOrWhiteSpace(configured) ? FallbackUrl : configured.Trim();
        Url = value.TrimEnd('/');
    }
}
