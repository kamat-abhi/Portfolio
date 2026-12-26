# Abhishek Kamat — Developer Portfolio

**Live website:** [https://abhi-kamat.doasp.net/](https://abhi-kamat.doasp.net/)  
**Source code:** [https://github.com/kamat-abhi/Portfolio](https://github.com/kamat-abhi/Portfolio)

A personal developer portfolio built as an **ASP.NET Core / Blazor Web App** on **.NET 10** (`net10.0`) with **Tailwind CSS v4**. It is hosted on **MonsterASP.NET** at [abhi-kamat.doasp.net](https://abhi-kamat.doasp.net/).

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

The app starts on **http://localhost:5080** (see `Properties/launchSettings.json`). Local development uses `ASPNETCORE_ENVIRONMENT=Development`, so `appsettings.Development.json` sets the site origin to `http://localhost:5080`.

Other useful commands:

```powershell
dotnet run -c Release --urls http://localhost:5080   # release build, explicit URL
dotnet build -c Release                               # build only
dotnet publish AbhishekKamat.Portfolio.csproj -c Release -o ./publish   # production output for MonsterASP.NET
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
appsettings.json               Production Site:Url (https://abhi-kamat.doasp.net)
appsettings.Development.json   Local development Site:Url (http://localhost:5080)
Data/PortfolioData.cs          Single source of truth for all site content
Services/SiteSettings.cs       Reads Site:Url / Site__Url, fallback http://localhost:5080
Services/JsonLdBuilder.cs      schema.org Person JSON-LD
Services/ContactValidator.cs   Contact form rules + mailto builder
Components/
  App.razor                    HTML shell, fonts, theme init script, CSS/JS asset links
  Routes.razor                 Router incl. NotFoundPage
  Layout/                      MainLayout, Navbar (desktop + mobile menu), Footer
  Pages/                       Home (head/SEO + sections), NotFound (/not-found), Error (/error), LoadingPage (/loading)
  Sections/                    Hero, About, Skills, Experience, Projects, Certifications(+Grid), Education, Contact(+Form), ProfileFrame
  UI/                          Icons, Logo, Reveal, SectionHeading, CopyButton, FieldError, LoadingState
Styles/app.css                 Tailwind v4 entry file
wwwroot/
  css/app.css                  Compiled Tailwind output (committed)
  js/site.js                   Theme toggle, mobile menu, scroll-spy, reveals, copy buttons, mailto helper
  fonts/                       Self-hosted Geist, JetBrains Mono, Instrument Serif (latin woff2)
  profile.jpg                  Hero portrait photo
  Abhishek-Kamat-Resume.pdf    Resume download
  og-image.png                 Open Graph / Twitter card (1200×630)
  favicon.svg
  certificates/                Certificate PDFs (Cisco, NPTEL, internships & training)
Design/og-image.html           Source for the OG image (not deployed)
```

## Configuration

All SEO URLs (canonical, Open Graph, Twitter, JSON-LD `url`, `robots.txt`, `sitemap.xml`) come from a single setting.

Production (`appsettings.json`):

```json
"Site": {
  "Url": "https://abhi-kamat.doasp.net"
}
```

Local development (`appsettings.Development.json`):

```json
"Site": {
  "Url": "http://localhost:5080"
}
```

- **Production default:** the published app runs in `Production`, so it automatically uses `https://abhi-kamat.doasp.net`.
- **Environment variable override:** `Site__Url` (double underscore) takes precedence over both JSON files — useful for staging or another domain.
  ```powershell
  $env:Site__Url = "https://your-domain.com"
  dotnet run -c Release
  ```
- On MonsterASP.NET, `Site__Url` can optionally be set in the website's environment variables panel if you ever host under a different domain.
- Add the origin **without** a trailing slash (a trailing slash is trimmed). A missing/blank value falls back to `http://localhost:5080`.
- `/robots.txt` and `/sitemap.xml` are generated at runtime from this value, so changing the env var needs no rebuild.

## Deployment — MonsterASP.NET (production)

The live site is hosted on **MonsterASP.NET**:

- URL: **https://abhi-kamat.doasp.net/**
- Hosting type: Windows / ASP.NET Core (IIS)

### 1. Publish the app

From the repository root:

```powershell
dotnet publish AbhishekKamat.Portfolio.csproj -c Release -o ./publish
```

The publish folder contains the compiled app, `wwwroot/` static assets (photo, certificates, resume, CSS, fonts) and the generated `web.config` for IIS. (Passing the `.csproj` path avoids the solution-level `--output` warning.)

If the hosting plan does not have the ASP.NET Core 10 runtime available, publish **self-contained** for Windows instead (larger, no runtime install needed on the server):

```powershell
dotnet publish AbhishekKamat.Portfolio.csproj -c Release -r win-x64 --self-contained true -o ./publish
```

### 2. Upload to MonsterASP.NET

1. Open the website in the MonsterASP.NET control panel.
2. Use **File Manager**, **FTP**, or **Web Deploy** to upload the **contents** of `./publish` into the site's root folder (`wwwroot` on the hosting account — the folder that should contain `web.config` directly).
3. If updating an existing deployment, remove old files first or overwrite cleanly so stale assets/runtime files don't remain.
4. Make sure the site's ASP.NET Core / .NET runtime setting supports **.NET 10** when using the framework-dependent publish.
