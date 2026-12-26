using System.Globalization;
using System.Security;
using AbhishekKamat.Portfolio.Components;
using AbhishekKamat.Portfolio.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor Web App with Interactive Server render mode enabled.
// Only the certificate filter and the contact form use interactivity; every other
// part of the site is rendered as static HTML on the server.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<SiteSettings>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

// Unknown routes render the custom 404 page while keeping the HTTP 404 status code.
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAntiforgery();

/* -------------------------------------------------------------------------- */
/*  SEO endpoints (runtime, so the Site:Url / Site__Url override always wins)  */
/* -------------------------------------------------------------------------- */

app.MapGet("/robots.txt", (SiteSettings site) =>
{
    var body =
        "User-Agent: *\n" +
        "Allow: /\n" +
        "\n" +
        $"Host: {site.Url}\n" +
        $"Sitemap: {site.SitemapUrl}\n";
    return Results.Text(body, "text/plain; charset=utf-8");
});

app.MapGet("/sitemap.xml", (SiteSettings site) =>
{
    var lastMod = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
    var xml =
        "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
        "<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">\n" +
        "<url>\n" +
        $"<loc>{SecurityElement.Escape(site.Url)}</loc>\n" +
        $"<lastmod>{lastMod}</lastmod>\n" +
        "<changefreq>monthly</changefreq>\n" +
        "<priority>1</priority>\n" +
        "</url>\n" +
        "</urlset>\n";

    return Results.Text(xml, "application/xml; charset=utf-8");
});

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
