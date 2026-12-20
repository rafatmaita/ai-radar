# AI Radar — design

**Date:** 2026-12-20 · **Size:** small project (short design)

## Intent / why
A personal bilingual (Arabic / English) web app that keeps its owner — a full-stack
MERN developer now learning ASP.NET Core, Blazor and .NET MAUI — up to date on
world AI trends and on the AI-era skills for *their* stacks. Building it in Blazor
is itself practice in the new stack.

## Goals
- Arabic by default (RTL), one-click switch to English (LTR); choice remembered.
- Sections:
  1. **Home / Dashboard** — headline trends, "last updated" date, learning progress.
  2. **Trends** — 8–12 trend cards (summary, why it matters to a developer, sources with dates).
  3. **Skills** — three tracks: *AI engineering (general)*, *MERN + AI*, *.NET (ASP.NET Core / Blazor / MAUI) + AI*;
     each grouped Beginner / Intermediate / Advanced, with resources; tick-off progress saved in the browser.
  4. **New ways of building** — workflows shown as "before AI → now".
  5. **MERN → .NET map** — concept mapping table (Express → Minimal APIs, Mongoose → EF Core, …).
- All content backed by the deep-research report in `reports/` (every item cites sources).

## Non-goals
- No backend, accounts, or live news feeds (that is phase 2 = option C: ASP.NET Core API).
- No MAUI app yet — but the structure must allow wrapping the UI in MAUI Blazor Hybrid later.

## Anti-goals
- Broken or half-translated Arabic (mixed-direction layout bugs, untranslated strings).
- Content without sources or with stale claims presented as current.

## Constraints
- .NET 10 SDK (installed: 10.0.401). Static hosting (GitHub Pages / Cloudflare Pages / Azure Static Web Apps).

## Approaches considered
- **A. Blazor WebAssembly (.NET 10) — chosen by the user.** Learns the new stack; static hosting; Razor Class Library reusable by MAUI Hybrid. Trade-off: bigger first load.
- B. Next.js — fastest/familiar, but teaches nothing new.
- C. ASP.NET Core API + Blazor + MAUI with live feeds — best freshness, much bigger; kept as phase 2 on top of A.

## Design (builder's calls, marked as mine)
- **Solution `AiRadar`:**
  - `AiRadar.UI` — Razor Class Library: pages, components, models, services, `.resx` UI strings, content JSON under `wwwroot/data/`. *(my call: everything shareable lives here for future MAUI reuse)*
  - `AiRadar.Web` — Blazor WebAssembly standalone host (thin).
  - `AiRadar.Tests` — xUnit + bUnit for content loading, localization selection and progress tracking.
- **Localization:** UI chrome via `IStringLocalizer` + `SharedResource.resx` / `SharedResource.ar.resx`.
  Content via JSON where every text field is `{ "en": "...", "ar": "..." }` (one file per section) — keeps translations side by side and easy to refresh. *(my call)*
  Culture stored in `localStorage`, applied at startup; switching reloads; `<html lang dir>` updated via JS interop.
- **Look:** clean custom CSS (no heavy UI kit), logical CSS properties (`margin-inline-start`) so RTL/LTR both work,
  Arabic-friendly font (IBM Plex Sans Arabic) with system fallback, light/dark via `prefers-color-scheme`. *(my call)*
- **Keeping it current:** content is data-only JSON + a `lastUpdated` field; a monthly research refresh can rewrite the JSON (offered separately).

## Left to the builder
Exact visual styling, component breakdown, card layouts, test granularity.
