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

### 3. Verify

After uploading, check:

- https://abhi-kamat.doasp.net/ — page loads over HTTPS with the correct theme/photo
- View source: canonical, `og:url`, `og:image` and JSON-LD all start with `https://abhi-kamat.doasp.net`
- https://abhi-kamat.doasp.net/robots.txt
- https://abhi-kamat.doasp.net/sitemap.xml
- Certificate filter and contact form are interactive (Blazor SignalR circuit connects)

> Re-publish and re-upload whenever you change `Data/PortfolioData.cs`, CSS, or static files. The production config already points at `https://abhi-kamat.doasp.net`, so no server-side URL setting is required.

### Other hosts

The app is a standard ASP.NET Core app, so it also runs on any other host:

**Azure App Service (Linux, .NET 10)**

1. Create a Web App with runtime **.NET 10** (Linux).
2. Set application setting `Site__Url = https://your-domain.com`.
3. Deploy the `./publish` output (zip deploy, GitHub Actions, or `az webapp up`).
4. `UseHsts` is enabled outside Development; `UseHttpsRedirection` is intentionally **not** enabled because the app runs behind a proxy that terminates HTTPS.

**IIS / Windows Server**

1. Install the **ASP.NET Core Hosting Bundle** for .NET 10.
2. Publish, then point an IIS site at the publish folder with an app pool set to **No Managed Code**.
3. Set `Site__Url` (environment variable or `web.config` `<aspNetCore>` `environmentVariables`) to the public HTTPS origin.
4. Bind HTTPS on the site; HSTS is emitted for non-Development environments.

**Docker / Kestrel behind nginx or another reverse proxy**

```bash
export Site__Url="https://your-domain.com"
export ASPNETCORE_URLS="http://0.0.0.0:8080"
dotnet AbhishekKamat.Portfolio.dll
```

Terminate TLS in front of Kestrel.

---

## Publishing source to GitHub

The source repository is [github.com/kamat-abhi/Portfolio](https://github.com/kamat-abhi/Portfolio) (branch `master`).

```powershell
git status
git add .
git commit -m "Docs: add live site and MonsterASP.NET deployment guide"
git push origin master
```

Notes:

- `bin/`, `obj/`, `.vs/`, `node_modules/` and `publish/` are ignored by `.gitignore` — don't commit build output.
- `wwwroot/css/app.css` **is** committed because it is the compiled Tailwind output required at runtime. Run `npm run build:css` before committing if Razor classes changed.
- GitHub Pages / Vercel / Netlify cannot host a Blazor Server app; deploy the `./publish` output to MonsterASP.NET (or another ASP.NET Core host) as described above.

---

## Updating content

Everything visible on the site comes from **`Data/PortfolioData.cs`** (`PortfolioData.Content`). Edit the values there — no Razor changes are needed.

### Profile photo

1. The hero portrait is stored at `wwwroot/profile.jpg` (400×400 source, cropped to the 4:5 frame by CSS).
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

Current certificate PDFs live in `wwwroot/certificates/`:

- `sanity-technologies-internship.pdf`
- `bsptcl-project-training.pdf`
- `introduction-to-networks.pdf`
- `introduction-to-cybersecurity.pdf`
- `python-essentials-1.pdf`
- `python-essentials-2.pdf`
- `cloud-computing.pdf`
- `introduction-to-machine-learning.pdf`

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
- Open-to-work status and current exploration (`Availability`, `Exploring`) are in `Profile` and shown in the hero pill and the About "At a glance" card.
- `Seo` controls the page title, meta description and keywords. `Seo.Title` is also used for Open Graph/Twitter titles.

## OG image, favicon and other static assets

- **OG / Twitter image:** `wwwroot/og-image.png` — 1200×630 PNG, referenced as `{Site:Url}/og-image.png` in Open Graph and Twitter meta tags. To regenerate, open `Design/og-image.html` in a browser at a 1200×630 viewport and capture it (e.g. headless Chrome screenshot) into `wwwroot/og-image.png`.
- **Profile photo:** `wwwroot/profile.jpg`.
- **Resume:** `wwwroot/Abhishek-Kamat-Resume.pdf` (see above).
- **Certificates:** `wwwroot/certificates/*.pdf`.
- **Favicon:** `wwwroot/favicon.svg`.
- **Fonts:** `wwwroot/fonts/` — Geist (variable), JetBrains Mono (variable), Instrument Serif (400 normal + italic).

## SEO and error handling notes

- `/` emits canonical, robots/googlebot, Open Graph, Twitter card, favicon and schema.org `Person` JSON-LD (built from `PortfolioData`).
- Canonical / OG / Twitter / JSON-LD URLs follow the active `Site:Url` (`https://abhi-kamat.doasp.net` in production, `http://localhost:5080` in Development).
- `/not-found` (used via `UseStatusCodePagesWithReExecute`) returns HTTP **404**, title `Page not found | Abhishek Kamat`, `meta robots="noindex"`, and no canonical/OG tags.
- `/error` is the production exception handler page (500 copy + "Try again" / "Back to home").
- `/loading` is a static loading-state preview.
- The theme is dark by default; the inline script in `Components/App.razor` restores a saved `light` choice from `localStorage` before first paint.
