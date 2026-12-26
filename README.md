# Abhishek Kamat — Developer Portfolio

A rebuild of the approved portfolio as an **ASP.NET Core / Blazor Web App** on **.NET 10** (`net10.0`) with **Tailwind CSS v4**.

The home page is rendered as static server-side HTML. Interactive Server (SignalR) is enabled **only** for two islands:

- the certificate category filter (`Components/Sections/CertificationsGrid.razor`)
- the contact form (`Components/Sections/ContactForm.razor`)

Theme switching, the mobile menu, scroll-spy, scroll reveals and copy buttons are plain vanilla JavaScript in `wwwroot/js/site.js`.

---

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (tested with 10.0.401)
- Node.js + npm — **only** needed if you change styles or Tailwind classes. The compiled stylesheet `wwwroot/css/app.css` is committed, so `dotnet run` never needs npm.

## Run locally

```powershell
dotnet run
```

The app starts on **http://localhost:5080** (see `Properties/launchSettings.json`).

Other useful commands:

```powershell
dotnet run -c Release --urls http://localhost:5080   # release build, explicit URL
dotnet build -c Release                               # build only
dotnet publish -c Release -o ./publish                # production output for deployment
```

## Building the CSS (Tailwind CSS v4)

Source of truth: `Styles/app.css` (design tokens, base styles, component utilities, keyframes, font-face rules) with `@source` directives that scan `Components/**/*.razor` and `wwwroot/js/**/*.js`.

```powershell
npm install          # once, restores the Tailwind CLI dev dependency
npm run build:css    # minified build -> wwwroot/css/app.css
npm run watch:css    # rebuild on change while developing
```

`wwwroot/css/app.css` is checked in and fingerprinted at runtime by `@Assets["css/app.css"]`, so the site runs without a Node step. If you add or rename Tailwind classes in Razor or JS, run `npm run build:css` and commit the regenerated file.

> `node_modules/`, `Styles/` and `Design/` are excluded from the published app in the `.csproj`.

## Project structure

```
Program.cs                     Pipeline: static assets, antiforgery, robots.txt, sitemap.xml, 404 re-execute
appsettings.json               Site:Url (canonical / OG / sitemap origin)
Data/PortfolioData.cs          Single source of truth for all site content
Services/SiteSettings.cs       Reads Site:Url / Site__Url, fallback http://localhost:5080
Services/JsonLdBuilder.cs      schema.org Person JSON-LD
Services/ContactValidator.cs   Contact form rules + mailto builder
Components/
  App.razor                    HTML shell, fonts, theme init script, CSS/JS asset links
  Routes.razor                 Router incl. NotFoundPage
  Layout/                      MainLayout, Navbar (desktop + mobile menu), Footer
  Pages/                       Home (head/SEO + sections), NotFound (/not-found), Error (/error), LoadingPage (/loading)
  Sections/                    Hero, About, Skills, Experience, Projects, Certifications(+Grid), Education, Contact(+Form)
  UI/                          Icons, Logo, Reveal, SectionHeading, CopyButton, FieldError, LoadingState
Styles/app.css                 Tailwind v4 entry file
wwwroot/
  css/app.css                  Compiled Tailwind output (committed)
  js/site.js                   Theme toggle, mobile menu, scroll-spy, reveals, copy buttons, mailto helper
  fonts/                       Self-hosted Geist, JetBrains Mono, Instrument Serif (latin woff2)
  Abhishek-Kamat-Resume.pdf    Resume download
  og-image.png                 Open Graph / Twitter card (1200×630)
  favicon.svg
  certificates/                Put certificate images / PDFs here
Design/og-image.html           Source for the OG image (not deployed)
```

## Configuration

All SEO URLs (canonical, Open Graph, Twitter, JSON-LD `url`, `robots.txt`, `sitemap.xml`) come from a single setting:

```jsonc
// appsettings.json
"Site": {
  "Url": "http://localhost:5080"
}
```

- **Production override (recommended):** environment variable `Site__Url` (double underscore). It takes precedence over `appsettings.json`.
  ```powershell
  $env:Site__Url = "https://your-domain.com"
  dotnet run -c Release
  ```
- Add the origin **without** a trailing slash (a trailing slash is trimmed). A missing/blank value falls back to `http://localhost:5080`.
- `/robots.txt` and `/sitemap.xml` are generated at runtime from this value, so changing the env var needs no rebuild.

## Deployment

The app is a standard ASP.NET Core app; any ASP.NET Core host works. Publish with:

```powershell
dotnet publish -c Release -o ./publish
```

### Azure App Service (Linux, .NET 10)

1. Create a Web App with runtime **.NET 10** (Linux).
2. Set application setting `Site__Url = https://your-domain.com`.
3. Deploy the `./publish` output (zip deploy, GitHub Actions, or `az webapp up`).
4. App Service terminates TLS and forwards HTTP; `UseHsts` (non-Development) is enabled, and `UseHttpsRedirection` is intentionally **not** enabled because the app runs behind a proxy that terminates HTTPS. If you need redirect-to-HTTPS behind a proxy, add `UseForwardedHeaders()` before `UseHttpsRedirection()`.

### IIS / Windows Server

1. Install the **ASP.NET Core Hosting Bundle** for .NET 10.
2. Publish, then point an IIS site at the publish folder with an app pool set to **No Managed Code**.
3. Set the `Site__Url` environment variable (or `web.config` `<aspNetCore>` `environmentVariables`) to the public HTTPS origin.
4. Bind HTTPS on the site; HSTS is emitted for non-Development environments.

### Any ASP.NET Core host (Docker, Kestrel behind nginx, etc.)

```bash
export Site__Url="https://your-domain.com"
export ASPNETCORE_URLS="http://0.0.0.0:8080"
dotnet AbhishekKamat.Portfolio.dll
```

Terminate TLS in front of Kestrel. `UseHttpsRedirection` is omitted on purpose (typical reverse-proxy setup); enable it together with forwarded headers if Kestrel itself should redirect.

---

## Updating content

Everything visible on the site comes from **`Data/PortfolioData.cs`** (`PortfolioData.Content`). Edit the values there — no Razor changes are needed.

### Profile photo

1. Add the image to `wwwroot/` (e.g. `wwwroot/profile.jpg`).
2. In `Profile`, set:
   - `Photo: "/profile.jpg"`
   - `PhotoAlt: "Portrait of Abhishek Kamat"` (describe the photo for screen readers)
3. When `Photo` is empty, the monogram `AK` frame is shown instead.

### Resume (PDF)

- File lives at `wwwroot/Abhishek-Kamat-Resume.pdf`.
- Replace that file to update the content. If you rename it, update both `Profile.ResumeUrl` (`"/New-Name.pdf"`) and `Profile.ResumeFileName` (`"New-Name.pdf"`, used for the download attribute).

### Project GitHub / demo links

In the `Projects` list, each `new Project(...)` has `GitHub:` and `Demo:` values:

- Both empty → the card shows the muted "GitHub & live demo links coming soon" state.
- Fill `GitHub: "https://github.com/..."` → "GitHub Repository" button appears.
- Fill `Demo: "https://..."` → "Live Demo" button appears.

### Certificates (fields + files)

Each `new Certification(...)` in `Certifications` accepts:

| Parameter | Purpose |
|---|---|
| `Id`, `Title`, `Issuer`, `Category` | Required. `Category` drives the filter pills (new categories appear automatically). |
| `IssueDate` | Optional, e.g. `"2025"` (shown as "Issued 2025"). |
| `CredentialId` | Optional credential / roll number. |
| `CredentialUrl` | Optional verification link ("View credential"). |
| `Image` | Optional cover image path, e.g. `"/certificates/cloud-computing.png"` — place the file in `wwwroot/certificates/`. When omitted, a generated "CERTIFICATE" plate is drawn. |
| `Pdf` | Optional certificate PDF, e.g. `"/certificates/cloud-computing.pdf"` — also in `wwwroot/certificates/`. |
| `Skills` | Optional list of skill tags shown on the card. |

When none of `CredentialUrl` / `Image` / `Pdf` are set, the card shows "Credential link coming soon".

### Achievements

`Achievements = []` is rendered as an optional "Achievements" block under the certificate grid only when the list is non-empty. Add entries with:

```csharp
Achievements =
[
    new Achievement(Title: "Hackathon finalist", Description: "…", Date: "2025", Link: "https://…"),
],
```

### Other content

- Contact details (`Email`, `Phone`, `PhoneHref`), social links (`GitHub`, `LinkedIn`), location, hero intro, about paragraphs, skills, experience, education and section headings are all in the same file.
- `Seo` controls the page title, meta description and keywords. `Seo.Title` is also used for Open Graph/Twitter titles.

## OG image, favicon and other static assets

- **OG / Twitter image:** `wwwroot/og-image.png` — 1200×630 PNG, referenced as `{Site:Url}/og-image.png` in Open Graph and Twitter meta tags. To regenerate, open `Design/og-image.html` in a browser at a 1200×630 viewport and capture it (e.g. headless Chrome screenshot) into `wwwroot/og-image.png`.
- **Resume:** `wwwroot/Abhishek-Kamat-Resume.pdf` (see above).
- **Favicon:** `wwwroot/favicon.svg`.
- **Fonts:** `wwwroot/fonts/` — Geist (variable), JetBrains Mono (variable), Instrument Serif (400 normal + italic).

## SEO and error handling notes

- `/` emits canonical, robots/googlebot, Open Graph, Twitter card, favicon and schema.org `Person` JSON-LD (built from `PortfolioData`).
- `/not-found` (used via `UseStatusCodePagesWithReExecute`) returns HTTP **404**, title `Page not found | Abhishek Kamat`, `meta robots="noindex"`, and no canonical/OG tags.
- `/error` is the production exception handler page (500 copy + "Try again" / "Back to home").
- `/loading` is a static loading-state preview.
- The theme is dark by default; the inline script in `Components/App.razor` restores a saved `light` choice from `localStorage` before first paint.
