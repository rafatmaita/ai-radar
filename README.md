# AI Radar · رادار الذكاء الاصطناعي

A personal, bilingual (Arabic RTL / English LTR) Blazor WebAssembly app that tracks AI trends and the
AI-era skills for three tracks: general AI engineering, **MERN + AI** and **.NET (ASP.NET Core, Blazor, MAUI) + AI**.

- **Dashboard**: a radar of the trends (quarter = area, ring = act now / next / watch) and your overall progress.
- **Trends**: sourced trend cards, grouped by horizon.
- **Skills**: three tracks × beginner / intermediate / advanced, with tick-off progress saved in your browser.
- **New ways of building**: before AI vs now, with one thing to try for each.
- **MERN → .NET map**: what you know in MERN and its .NET counterpart.

**Live site:** https://rafatmaita.github.io/ai-radar/ (redeployed on every push to `main`).

Research behind the content: `reports/AI trends and developer skills 2026.md` (as of 2026-12-20).

## Run

```bash
dotnet run --project src/AiRadar.Web
```

Opens on the port in `src/AiRadar.Web/Properties/launchSettings.json` (http://localhost:5062).
Arabic is the default; the button in the top bar switches language (the choice is remembered).

## Test

```bash
dotnet test AiRadar.slnx
```

The tests include `ContentCompletenessTests`, which fail if any content text lacks Arabic or English,
a trend or workflow lacks a source, an id is duplicated, or an Arabic "و"/"ب" is glued to a Latin word.

## Publish (static hosting)

```bash
dotnet publish src/AiRadar.Web -c Release -o publish
```

Upload `publish/wwwroot` to any static host. Deep links (`/skills`) and the language switch (which reloads
the current URL) need the host to fall back to `index.html`; the publish output already includes:

- **GitHub Pages**: `.nojekyll` (otherwise `_framework/` and `_content/` are hidden) and `404.html`
  (a copy of `index.html`, made at publish, that boots the app on any route).
- **Azure Static Web Apps**: `staticwebapp.config.json` with a navigation fallback.
- **Cloudflare Pages / Netlify**: SPA fallback works out of the box (or add a `_redirects` rule `/* /index.html 200`).

If it's served from a sub-path (e.g. `https://you.github.io/ai-radar/`), change `<base href="/">` in
`src/AiRadar.Web/wwwroot/index.html` to that sub-path.

**This repo deploys itself**: `.github/workflows/pages.yml` runs the tests, publishes, sets the base path
to `/<repo name>/` in `index.html` and `404.html`, and deploys to GitHub Pages on every push to `main`
(Settings → Pages → Source: GitHub Actions). Local `dotnet run` keeps `<base href="/">`.

## Project layout

| Project | Role |
|---|---|
| `src/AiRadar.UI` | Razor Class Library: pages, components, services, `.resx` UI strings, content JSON. Shared so a future MAUI Blazor Hybrid app can host the same UI. |
| `src/AiRadar.Web` | Thin Blazor WebAssembly host (startup culture, `index.html`). |
| `tests/AiRadar.Tests` | xUnit + bUnit tests. |

## Updating the content

All content lives in `src/AiRadar.UI/wwwroot/data/*.json`; every text field is `{ "en": "…", "ar": "…" }`.

1. Edit or regenerate the JSON (keep the ids of skills you've ticked, or their progress is dropped).
2. Update `meta.json` → `lastUpdated`.
3. Run `dotnet test AiRadar.slnx`. The content tests are the gate.
4. **Restart `dotnet run`** (rebuild). The dev server caches static-file sizes at build time, so a JSON file edited while it runs fails to load.

Interface strings (buttons, headings) are in `src/AiRadar.UI/Resources/SharedResource.resx` (English) and
`SharedResource.ar.resx` (Arabic); a test fails if the Arabic file is missing a key.

## Notes on Arabic and English in one page

- The layout uses only CSS logical properties (`margin-inline-start`, …), so one stylesheet serves RTL and LTR.
- `.NET`, `C#`, `F#`, `C++` inside Arabic text are wrapped in Unicode left-to-right isolates automatically
  (`LocalizedText.Get`), otherwise RTL rendering shows them as `NET.` / `#C`.
- SVG numbers are always formatted with the invariant culture (Arabic formats `214.85` as `214٫85`, which SVG rejects).
