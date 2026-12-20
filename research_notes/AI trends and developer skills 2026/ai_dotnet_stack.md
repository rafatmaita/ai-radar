# AI in the .NET Ecosystem (ASP.NET Core, Blazor, .NET MAUI), state as of 2026-12-20

> **Premise correction (read first):** The brief asked about ".NET 11 previews if any". In fact **.NET 11 reached GA on November 10, 2026** (STS, 2 years) with **C# 15**, and **.NET 8 and .NET 9 reached end of support the same day**. **.NET 10 remains the current LTS** (supported to November 10, 2028). A learning app built on Blazor WebAssembly / .NET 10 is still on a fully supported LTS. Several of the newest AI UI pieces (for example `Microsoft.AspNetCore.Components.AI`) are tied to .NET 11 and are experimental. Sources: [.NET 11 GA post, devblogs, 2026-11-10](https://devblogs.microsoft.com/dotnet/?p=61205); [Announcing .NET 10, devblogs, 2025-11-11](https://devblogs.microsoft.com/dotnet/announcing-dotnet-10/).
>
> **Evidence labels used below:** **[fetched]** = I opened the primary page and read it. **[snippet]** = search-result snippet or summary only; I did not open the page. Treat [snippet] items as needing verification before they go into the app as hard facts.

---

## Q1. .NET 10 (LTS) highlights for ASP.NET Core, Blazor and MAUI; .NET 11 status in late 2026; C# 14 (and C# 15)

### Takeaway
.NET 10 (LTS, Nov 11 2025) is the stable base. Its main additions: Blazor state persistence and reconnection, Minimal API validation, SSE, OpenAPI 3.1, passkeys, a MAUI XAML source generator, and C# 14 (extension members, the `field` keyword). .NET 11 (STS, GA Nov 10 2026) adds C# 15 union types, async validation, OpenAPI 3.2, a `dotnet new mcpserver` template, experimental Blazor AI components, and moves MAUI to CoreCLR by default.

### Cited Findings

**Release and support dates**
- .NET 10 was announced on November 11, 2025 at .NET Conf 2025. It is LTS, supported until November 10, 2028. Visual Studio 2026, C# 14 and Aspire 13 shipped alongside it. [snippet] [Announcing .NET 10](https://devblogs.microsoft.com/dotnet/announcing-dotnet-10/); [The Register, 2025-11-12](https://www.theregister.com/2025/11/12/net_10_c_14_visual/); [InfoQ](https://www.infoq.com/news/2025/11/dotnet-10-release).
- .NET 11 was released on November 10, 2026. It is a Standard Term Support (STS) release with 2 years of support. STS and LTS have the same quality and servicing policy and differ only in length. .NET 8 and .NET 9 reached end of support on November 10, 2026. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205).
- Wikipedia lists .NET 11 end of support as November 14, 2028. [snippet] [Wikipedia .NET](https://en.wikipedia.org/wiki/.NET).
- **Conflict:** The .NET Conf 2026 dates are given as Nov 10–13 (official post: "two days of Microsoft sessions, and two days of Community Days") and as Nov 10–12 in the dev.to recap. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205); [fetched] [dev.to recap, 2026-11-18](https://dev.to/adrianbailador/net-conf-2026-recap-net-11-goes-ga-with-runtime-async-union-types-and-an-ai-first-sdk-3k5e).

**ASP.NET Core 10 / Blazor 10** ([fetched] [What's new in ASP.NET Core 10](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0))
- **Blazor state:** The `[PersistentState]` attribute declaratively persists public properties during prerendering, replacing manual `PersistentComponentState` code. Circuit state persistence keeps a server-side session alive through network drops, tab throttling and pausing.
- **Blazor reconnection:** A `ReconnectModal` component in the Blazor Web App template works under strict CSP. It adds a new `retrying` state and a `components-reconnect-state-changed` event.
- **Blazor WebAssembly loading:** Framework assets are preloaded via `<link rel="preload">` (standalone) or the `<ResourcePreloader />` component (Blazor Web App). JS module fingerprinting works for standalone WASM. `WasmEnableHotReload` is on by default in Debug.
- **Not-found pages:** The `NotFoundPage` parameter and `NavigationManager.NotFound()` give a standard 404 across static SSR, interactive and streaming rendering.
- **Forms:** Nested object and collection validation via `AddValidation()` plus `[ValidatableType]` (source-generated). New `InputHidden` component.
- **JS interop:** Adds `InvokeConstructorAsync`, `GetValueAsync` and `SetValueAsync`.
- **Minimal APIs:** Built-in validation via `AddValidation()` returns 400 on failure, with `DisableValidation()` per endpoint. Server-Sent Events via `TypedResults.ServerSentEvents(...)` streaming `SseItem<T>`, which is directly useful for streaming LLM tokens. Empty form strings bind as null.
- **OpenAPI:** 3.1 is the default and requires Microsoft.OpenApi 2.0, which breaks transformers. YAML output is available, and XML doc comments are included.
- **Auth:** Passkeys (WebAuthn/FIDO2) in ASP.NET Core Identity and the Blazor template. API endpoints return 401/403 instead of login redirects. New Identity and auth metrics.
- **Misc:** `.localhost` TLD dev certs (`dotnet new web --localhost-tld`). Kestrel, IIS and HTTP.sys release idle memory automatically.

**C# 14 (ships with .NET 10)** ([fetched] [What's new in C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14), page updated 2026-11-25)
- **Extension members:** an `extension(...)` block that adds extension properties, static extension members and operators.
- **`field` keyword:** property accessors can use a compiler-synthesized backing field.
- **Null-conditional assignment:** `customer?.Order = ...`.
- `nameof(List<>)` works with unbound generics.
- Implicit `Span<T>`/`ReadOnlySpan<T>` conversions.
- Modifiers (`ref`, `out`, `in`, `scoped`) on simple lambda parameters.
- `partial` constructors and events.
- User-defined compound assignment operators.
- New preprocessor directives for file-based apps.

**.NET MAUI 10** ([fetched] [What's new in .NET MAUI for .NET 10](https://learn.microsoft.com/en-us/dotnet/maui/whats-new/dotnet-10), updated 2026-08-19)
- The stated focus is product quality. MAUI ships as a workload plus NuGet packages.
- **XAML source generator:** `<MauiXamlInflator>SourceGen</MauiXamlInflator>` (RC1+).
- **XAML namespaces:** Global xmlns (`http://schemas.microsoft.com/dotnet/maui/global`). Implicit xmlns is opt-in and needs `EnablePreviewFeatures`.
- **Aspire:** A new Aspire service-defaults template for MAUI. `builder.AddServiceDefaults()` wires OpenTelemetry and service discovery.
- **HybridWebView and BlazorWebView:** HybridWebView gains `InvokeJavaScriptAsync` without a return type and `WebViewInitializing`/`WebViewInitialized` events. Both views can intercept web requests via `WebResourceRequested`.
- **Deprecated or removed:** ListView, TableView and the cells are deprecated (use CollectionView). `MessagingCenter` is now internal (use CommunityToolkit.Mvvm `WeakReferenceMessenger`). `DisplayAlert` becomes `DisplayAlertAsync`. Animation methods gain `*Async` replacements.
- **Other APIs:** Improved SafeAreaEdges. `MediaPicker.PickMultipleAsync` with resize. Nullable DatePicker/TimePicker.
- **Platforms:** Android API 36 is the default, with JDK 21 support and `dotnet run` for Android. CoreCLR on Android is experimental via `UseMonoRuntime=false`. iOS 18.2 / macOS 15.2 bindings.

**.NET 11 (GA Nov 10 2026)**: platform, languages and libraries ([fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205))
- **C# 15:** union types with exhaustiveness checking, closed hierarchies, collection-expression arguments (`[with(StringComparer.OrdinalIgnoreCase), ...]`), extension indexers, labeled `break`/`continue`. Memory-safety work is still in preview. Docs: https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15
- **SDK:** Native AOT CLI host on by default, warm MSBuild server, `#:include` for file-based apps, `dotnet watch` with Aspire app-host integration, NuGet minimum package publication age setting.
- **Runtime Async:** The official post calls it **preview**, enabled with `<Features>runtime-async=on</Features>`. **Conflict:** the dev.to recap says it "no longer requires `EnablePreviewFeatures`" and that the BCL is compiled with runtime-async on. Treat the official "preview, opt-in" wording as authoritative. [fetched] [dev.to recap](https://dev.to/adrianbailador/net-conf-2026-recap-net-11-goes-ga-with-runtime-async-union-types-and-an-ai-first-sdk-3k5e).
- **Libraries:** Zstandard in `System.IO.Compression`, `System.Text.Json` support for C# and F# unions, LINQ `FullJoin`. Numerics adds `Decimal32/64/128` and generic `Complex<T>` (recap only).
- **EF Core 11:** fewer joins and better `GroupBy`. Complex types and JSON columns work with TPT/TPC. SQL Server vector indexes and approximate vector search are **experimental**.
- **Breaking change to note:** A reader comment reports altered double-to-decimal conversion. Microsoft compatibility note: https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/decimal-biginteger-floating-point-conversions (comment unverified; the doc link comes from the post).

**ASP.NET Core 11 / Blazor 11** ([fetched] [What's new in ASP.NET Core and Blazor in .NET 11](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11). The page still carries a "preview-stage article" banner, and I did not read its last ~5k characters.)
- **Validation:** async validation via `AsyncValidationAttribute`, `IAsyncValidatableObject`, Blazor `RegisterAsyncFieldValidator` and `IsValidationPending`. Validation messages are localized via `AddLocalization()` plus `AddValidation()`, which is relevant to an Arabic/English app.
- **Minimal APIs:** C# unions in JSON bodies (not in route, query or header). `[ShortCircuit]` attribute. Endpoint filters run even when binding fails.
- **OpenAPI 3.2** is the default, and `SseItem<T>` produces an `itemSchema` for `text/event-stream`.
- **Static SSR:** client-side validation for forms, `[SupplyParameterFromTempData]` and `[SupplyParameterFromSession]`, a `CacheView` component, QuickGrid URL-based paging and sorting. Antiforgery middleware is no longer required.
- **Interactive Server:** `Circuit.RequestCircuitPauseAsync`. Opt-in auto-pause on inactive tabs (`Microsoft.AspNetCore.Components.Server.AutoPause`). Auth refresh without reconnect.
- **Blazor WebAssembly:** `IHostedService` support. `Microsoft.AspNetCore.Components.Gateway` replaces DevServer for standalone apps. Environment variables are available via `IConfiguration`. New `blazor-wasm-servicedefaults` template for Aspire.
- **Virtualize and components:** Virtualize supports variable item heights, `ScrollToItemAsync`, and experimental `AnchorMode` (ASP0030). New `EnvironmentView`, `BasePath` and `DisplayName<TValue>` components.
- **SignalR:** client-side cancellation of hub invocations and auth refresh.
- **Other:** native OpenTelemetry attributes, Zstandard response compression on by default, and the `mcpserver` template ships in the SDK.
- **Attribution conflict:** The dev.to recap credits "persistent component state and circuit pause/resume" to Blazor 11. Per the official notes, `[PersistentState]` and circuit persistence are .NET 10; .NET 11 adds the **server-triggered** and **automatic** pause. [fetched] [ASP.NET Core 10 notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0); [fetched] [ASP.NET Core 11 notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11).

**.NET MAUI 11** ([fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205); [snippet] [What's new in .NET MAUI for .NET 11](https://learn.microsoft.com/en-us/dotnet/maui/whats-new/dotnet-11); [snippet] [MAUI moves to CoreCLR, devblogs 2026-05-13](https://devblogs.microsoft.com/dotnet/dotnet-maui-moves-to-coreclr-in-dotnet-11/); [snippet] [InfoQ 2026-11](https://infoq.com/news/2026/11/dotnet-maui-11-coreclr-hotreload/))
- **Runtime:** CoreCLR (not Mono) is the default runtime across MAUI platforms. Native AOT is opt-in, with experimental Android support. A Mono opt-out remains available through .NET 11 servicing. **Conflict on timing:** CoreCLR became default in Preview 4 per some sources; one says it was the only runtime in Preview 6.
- **Hot Reload:** XAML Incremental Hot Reload is **preview**, enabled by default in Debug builds.
- **Handlers and packages:** implicit XAML namespaces, `CollectionView2` handler on Windows, handler-based Android Shell. `Microsoft.Maui.Controls.Compatibility` no longer ships.
- **APIs and tooling** [snippet]: a new `Passkeys` class in `Microsoft.Maui.Authentication`, Map pin clustering, FastDeploy2 on Android, and `dotnet watch` Hot Reload on physical iOS devices. Xcode 27 needs scene-lifecycle migration.

### Inferences
- For the Blazor WASM / .NET 10 learning app, stay on .NET 10 LTS for production. Treat .NET 11 features (unions, async validation, OpenAPI 3.2, Blazor AI components) as "what's next" lessons. .NET 11 is STS and ends around the same time as .NET 10 (Nov 2028), so there is no support-length reason to jump.
- The most AI-relevant .NET 10 web primitive is `TypedResults.ServerSentEvents` / `SseItem<T>`, which streams LLM tokens from a Minimal API to a Blazor or JS client. It is the .NET equivalent of Express `res.write` SSE.
- Localized validation messages in ASP.NET Core 11 matter for an Arabic/English app. On .NET 10, resource-file localization is the route.

### Gaps
- I did not read the full .NET 10 announcement post; .NET 10 runtime and perf highlights are not captured.
- .NET 10 **render modes**: the four Blazor render modes and what changed for them in .NET 10 were not researched within the budget. The [ASP.NET Core 10 notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0) list no new render mode.
- The final ~16k characters of the ASP.NET Core 10 notes and ~5k of the ASP.NET Core 11 notes were not read.
- The exact .NET 11 MAUI "what's new" page was not opened directly.

---

## Q2. Microsoft AI stack for .NET: libraries, package IDs, versions, status

### Takeaway
The 2026 stack is layered:
- **Microsoft.Extensions.AI** (`IChatClient`/`IEmbeddingGenerator`, GA, v11.1.0 as of Dec 8 2026) is the universal abstraction, the ".NET equivalent of the Vercel AI SDK's provider interface".
- **Microsoft.Extensions.VectorData** provides vector-store abstractions (GA May 2025).
- **Microsoft Agent Framework** (`Microsoft.Agents.AI`, 1.0 GA April 2026, v1.29.0 Dec 2026) is the agent and workflow layer and the successor to Semantic Kernel and AutoGen.
- **ModelContextProtocol** (official C# SDK; 1.0 Mar 2026, 2.x since Jul 2026) handles MCP servers and clients.
- Official **OpenAI** (2.15.0) and **Anthropic** (12.x) SDKs plug in under `IChatClient`.
- **Foundry Local** (GA Apr 2026) and Ollama provide local models.

### Cited Findings

**Microsoft.Extensions.AI (MEAI)**
- The NuGet package `Microsoft.Extensions.AI` is at **11.1.0 (2026-12-08)**. History:

  | Version | Date |
  |---|---|
  | 11.1.0 | 2026-12-08 |
  | 11.0.1 | 2026-11-21 |
  | 11.0.0 | 2026-11-10 |
  | 10.11.1 | 2026-11-20 |
  | 10.11.0 | 2026-10-14 |

  `Microsoft.Extensions.AI.Abstractions` defines `IChatClient` and `IEmbeddingGenerator<TInput,TEmbedding>`. The main package adds automatic function/tool invocation, telemetry and caching via DI and middleware patterns. [fetched] [NuGet Microsoft.Extensions.AI](https://www.nuget.org/packages/Microsoft.Extensions.AI)
- MEAI and VectorData abstractions were announced GA on May 21, 2025. Vector store connector implementations were still preview at that time, with GA "in the coming weeks". [snippet] [devblogs 2025-05-21](https://devblogs.microsoft.com/dotnet/ai-vector-data-dotnet-extensions-ga/)
- The .NET 11 post describes MEAI as abstractions such as `IChatClient` and `IEmbeddingGenerator`, available as NuGet packages. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)
- `Microsoft.Extensions.AI.OpenAI` is the "implementation of generative AI abstractions for OpenAI-compatible endpoints". [fetched] [NuGet OpenAI "Used by"](https://www.nuget.org/packages/OpenAI)

**Microsoft.Extensions.VectorData**
- The abstractions (`Microsoft.Extensions.VectorData.Abstractions`) were first released in Oct 2024 [snippet] ([SK blog 2024-10-29](https://devblogs.microsoft.com/semantic-kernel/microsoft-extensions-vectordata-abstractions-now-available/)) and reached GA on May 21, 2025 [snippet] ([devblogs](https://devblogs.microsoft.com/dotnet/ai-vector-data-dotnet-extensions-ga/)). Use them for RAG: a common API over Qdrant, Azure AI Search, Postgres, SQLite, in-memory and other stores.
- The aichatweb template uses a `JsonVectorStore` / local on-disk vector store for prototyping. [fetched] [AI templates quickstart](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/ai-templates)

**Microsoft Agent Framework (MAF)**
- Introduced in preview on Oct 1, 2025. [snippet] [devblogs](https://devblogs.microsoft.com/dotnet/introducing-microsoft-agent-framework-preview/)
- Release Candidate in Feb 2026, positioned as "the successor to Semantic Kernel and AutoGen". Migration guide published. [snippet] [Agent Framework blog 2026-02-19](https://devblogs.microsoft.com/agent-framework/migrate-your-semantic-kernel-and-autogen-projects-to-microsoft-agent-framework-release-candidate/); [InfoQ 2026-02](https://infoq.com/news/2026/02/ms-agent-framework-rc)
- **1.0 GA on April 3, 2026** for .NET and Python. Stable surface: the agent abstraction, service connectors, middleware, memory/context providers, graph workflows and multi-agent orchestration. Upgrading from RC is a version bump. MCP support is included, and A2A was "coming soon" at launch. [snippet] [Agent Framework 1.0 post](https://devblogs.microsoft.com/agent-framework/microsoft-agent-framework-version-1-0/); [Visual Studio Magazine 2026-04-06](https://visualstudiomagazine.com/articles/2026/04/06/microsoft-ships-production-ready-agent-framework-1-0-for-net-and-python.aspx)
- An "Agent Framework harness" GA was reported in Aug 2026. [snippet, title only] [InfoQ 2026-08](https://infoq.com/news/2026/08/agent-framework-harness-ga)
- NuGet `Microsoft.Agents.AI` is at **1.29.0 (2026-12-07)**. Recent history: 1.28.0 (11-06), 1.27.0 (10-30), 1.26.0 (10-23), 1.25.0 (10-14). Target frameworks: .NET 10 (with .NET 11 compatible), .NET Standard 2.0 and .NET Framework 4.7.2. Description: "comprehensive .NET library for building, orchestrating, and deploying AI agents", covering single agents and multi-agent workflows. [fetched] [NuGet Microsoft.Agents.AI](https://www.nuget.org/packages/Microsoft.Agents.AI)
  - **Conflict:** secondary guides state a minimum of ".NET 8+" or ".NET 9+". The NuGet TFMs above suggest broad support. [snippet] [digitalapplied guide](https://www.digitalapplied.com/blog/microsoft-agent-framework-1-0-dotnet-python-guide)
- In .NET 11, MAF builds agents with tools, conversation state and workflows, connects to MCP tools, and exposes **AG-UI** endpoints. The AG-UI hosting integration is **prerelease**. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)
- ASP.NET Core exposes MAF agents as AG-UI endpoints via `AddAGUIServer` / `MapAGUIServer`. The **stable AG-UI .NET SDK** provides `AGUIChatClient`, an `IChatClient` that connects to remote agents. [fetched] [Blazor AI components post, 2026-09-28](https://devblogs.microsoft.com/dotnet/?p=60895)

**Semantic Kernel status**
- Microsoft calls Agent Framework the successor to SK and AutoGen. An official migration guide exists: SK has specific agent classes such as `ChatCompletionAgent`, whereas MAF uses a single base abstraction. [snippet] [Learn: migrate from Semantic Kernel](https://learn.microsoft.com/en-us/agent-framework/migration-guide/from-semantic-kernel); [SK RC migration guide](https://learn.microsoft.com/en-us/semantic-kernel/support/migration/agent-framework-rc-migration-guide)
- **Earlier messaging differed:** a Nov 2025 Foundry blog said SK and AutoGen "will continue to be supported". [snippet] [techcommunity](https://techcommunity.microsoft.com/blog/azure-ai-foundry-blog/-/4468094)

**MCP C# SDK (`ModelContextProtocol`)**
- Microsoft partnered with Anthropic on the official C# SDK, announced April 2, 2025. [snippet] [developer.microsoft.com](https://developer.microsoft.com/blog/microsoft-partners-with-anthropic-to-create-official-c-sdk-for-model-context-protocol/)
- **v1.0 on March 5, 2026.** It fully supports the MCP spec 2025-11-25 and adds client authorization-server discovery, icons for tools, resources and prompts, and experimental "tasks". [snippet] [devblogs 2026-03-05](https://devblogs.microsoft.com/dotnet/release-v10-of-the-official-mcp-csharp-sdk/); [InfoQ](https://infoq.com/news/2026/03/mcp-csharp-v1/); [InfoWorld](https://www.infoworld.com/article/4141959/mcp-c-sharp-sdk-1-0-arrives-with-improved-authorization-server-discovery.html)
- Packages [snippet] ([NuGet ModelContextProtocol.Core 1.0.0](https://www-1.nuget.org/packages/ModelContextProtocol.Core/1.0.0); [versioning policy](https://csharp.sdk.modelcontextprotocol.io/versioning.html)). Apache-2.0 licensed.
  - `ModelContextProtocol.Core` for a minimal dependency footprint.
  - `ModelContextProtocol` for most projects (hosting and DI).
  - A third package, presumably `ModelContextProtocol.AspNetCore` for HTTP transport (name inferred, not verified).
- **v2.0 on July 28, 2026**, implementing spec 2026-07-28. The HTTP server transport is **stateless by default** (v1 was stateful). The GitHub releases page lists **v2.2.0**. [snippet] [devblogs ?p=60488](https://devblogs.microsoft.com/dotnet/?p=60488); [GitHub releases](https://github.com/modelcontextprotocol/csharp-sdk/releases)
- The .NET 11 SDK ships an MCP server template: `dotnet new mcpserver -o MyMcpServer`, using the official MCP C# SDK. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)

**AI project templates**
- `dotnet new install Microsoft.Extensions.AI.Templates`, then `dotnet new aichatweb --provider {azureopenai|openai|ollama} --vector-store local`. [fetched] [AI templates quickstart](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/ai-templates) (updated 2026-07-21). The generated app is a Blazor Interactive Server app with:
  - `IChatClient` and `IEmbeddingGenerator` registered in DI
  - `JsonVectorStore`
  - SQLite ingestion of `wwwroot/Data` documents
  - a chat UI with citations
- Ollama defaults in the template: `http://localhost:11434` with `llama3.2` (chat) and `all-minilm` (embeddings), via `OllamaApiClient`. [fetched] [same page](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/ai-templates)
- The quickstart still shows `--Framework net9.0` and `.NET 9.0 SDK` prerequisites. I did not verify whether the template now offers net10.0 or net11.0, or whether it is still "preview".
- History: the template preview launched March 6, 2025. [snippet] [devblogs](https://devblogs.microsoft.com/dotnet/announcing-dotnet-ai-template-preview1)

**Aspire (formerly .NET Aspire) AI integrations**
- Aspire 13 shipped on Nov 11, 2025. [snippet] [Aspire blog](https://devblogs.microsoft.com/aspire/aspire13/)
- 13.1 (Dec 2025) added MCP support so AI coding agents can inspect the app and resources. [snippet] [Aspire 13.1](https://devblogs.microsoft.com/aspire/aspire-13-1-holiday-gift/); [InfoQ](https://www.infoq.com/news/2026/01/dotnet-aspire-13-1-release)
- 13.2 (Mar 23, 2026) overhauled the Foundry integration for "next-gen Microsoft Foundry" and added a TypeScript AppHost and an AI-agent-native CLI. [snippet] [Aspire 13.2](https://devblogs.microsoft.com/aspire/aspire-13-2-announcement/); [VS Magazine](https://visualstudiomagazine.com/Articles/2026/03/25/NET-Aspire-13-2-Adds-AI-Agent-CLI-TypeScript-AppHost-Support.aspx)
- 13.5 (Aug 2026) added Foundry Local capabilities. [snippet] [Aspire blog ?p=501](https://devblogs.microsoft.com/aspire/?p=501); [GitHub releases](https://github.com/microsoft/aspire/releases)
- 13.6 (Oct 2026) added Microsoft Foundry Toolboxes, MongoDB replica sets and Blazor WASM debugging, and **removed the GitHub Models integration**. [snippet] [InfoQ 2026-10](https://infoq.com/news/2026/10/dotnet-aspire-13-6-release)
- In .NET 11, `dotnet watch` integrates with the Aspire app host. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)

**Microsoft Foundry / Foundry Local / Windows AI**
- **Foundry Local GA on April 9, 2026**, positioned as a cross-platform way to add local AI. C#: `dotnet add package Microsoft.AI.Foundry.Local`. The getting-started guide lists .NET 9+ and a DirectX 12 GPU as prerequisites. At Build 2026, the C# SDK started targeting lower frameworks and moved to WinML 2.0. [snippet] [Foundry blog](https://devblogs.microsoft.com/foundry/foundry-local-ga/); [Learn get started](https://learn.microsoft.com/fil-ph/windows/ai/foundry-local/get-started)
- **Windows AI APIs / Phi Silica:** A Nov 13, 2026 Microsoft post describes a transition from **Phi Silica to "Aion Instruct"**. Rollout to Windows Insider devices from Nov 20, 2026, with retail completion planned for **January 2027**. [snippet] [Foundry on Windows blog](https://devblogs.microsoft.com/foundry-on-windows/?p=140); [Microsoft Foundry on Windows](https://developer.microsoft.com/windows/ai/)

**Official model-provider SDKs**
- **OpenAI** (`OpenAI` NuGet): 2.15.0 (2026-11-05). Owner OpenAIOfficial, repo github.com/openai/openai-dotnet, "generated from our OpenAPI specification in collaboration with Microsoft". [fetched] [NuGet OpenAI](https://www.nuget.org/packages/OpenAI)
- **Anthropic** (`Anthropic` NuGet): the official C# SDK. Install with `dotnet add package Anthropic`; it targets .NET Standard 2.0 and **implements `IChatClient`** from MEAI. Its first official version is 10 (the name previously belonged to the tryAGI community SDK, now `tryAGI.Anthropic`). The newest version seen in search results is 12.39.0 (Jul 24 2026); mirrors showed varying versions, so check NuGet for the current one. Do not confuse it with the unaffiliated `Anthropic.SDK`. [snippet] [Claude Platform C# SDK docs](https://platform.claude.com/docs/en/cli-sdks-libraries/sdks/csharp.md); [NuGet Anthropic](https://www.nuget.org/packages/Anthropic/); [NuGet Anthropic.SDK](https://www.nuget.org/packages/Anthropic.SDK)

**EF Core and Mongo vector search** (RAG-adjacent)
- EF Core 11: SQL Server vector indexes and approximate vector search are experimental. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)
- MongoDB EF Core provider (`MongoDB.EntityFrameworkCore`; 11.0.0 listed):
  - Supports EF Core 10 on .NET 10+.
  - Has Atlas Vector Search via `IsVectorIndex()` and `VectorSearch()`. Vector search first shipped in 8.3.x/9.0.2.
  - A Jan 7 2026 devblogs post covers Queryable Encryption plus vector search.
  - **Conflict:** a MongoDB Jira "Vector search support (EF10)" ticket shows as Unresolved.
  - [snippet] [GitHub mongo-efcore-provider](https://github.com/mongodb/mongo-efcore-provider); [MongoDB release notes](https://www.mongodb.com/docs/entity-framework/current/reference/release-notes/); [devblogs 2026-01-07](https://devblogs.microsoft.com/dotnet/mongodb-efcore-provider-queryable-encryption-vector-search/); [Atlas vector search docs](https://www.mongodb.com/docs/entity-framework/current/interact-data/atlas-vector-search/); [Jira EF-277](https://jira.mongodb.org/browse/EF-277)

**.NET Skills / agent tooling**
- `.NET Skills` (https://github.com/dotnet/skills) provides task-specific guidance for coding agents. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)

### Inferences
- **Mental model for a MERN developer:**
  - `IChatClient` corresponds to the Vercel AI SDK `LanguageModel` / LangChain `ChatModel`.
  - `IEmbeddingGenerator` corresponds to an embeddings call.
  - `VectorStore` / `VectorStoreCollection` corresponds to a vector DB client.
  - MAF `AIAgent` + workflows correspond to LangGraph or the OpenAI Agents SDK.
  - `ModelContextProtocol` is the C# counterpart of `@modelcontextprotocol/sdk`.
- **What to learn now:** MEAI first, because every provider SDK, including Anthropic's official one, plugs into `IChatClient`. MAF is the only agent framework to invest in. Learn SK only to read or migrate legacy code.
- **MCP version choice:** for new MCP servers, start on v2.x, which is stateless HTTP by default. v1-era tutorials assume stateful sessions.
- **Version-line choice:** MEAI has two active lines: 10.11.x, a Nov 20 2026 patch release, and 11.x since Nov 10. For a .NET 10 app, 10.11.x is the safe pin unless 11.x is confirmed to target net10.0 (see Gaps).

### Gaps
- Whether `Microsoft.Extensions.AI` 11.x supports `net10.0` / `netstandard2.0` is unverified. I did not inspect the TFM list on the NuGet page.
- The current `Microsoft.Extensions.VectorData.Abstractions` version and connector GA status as of Dec 2026 were not researched within the budget.
- The current aichatweb template version, its supported TFMs and its GA/preview status are unverified; the docs still show net9.0.
- The latest Aspire version as of Dec 2026 is unknown. 13.6 (Oct 2026) is the latest seen. Whether Aspire has a first-party Ollama hosting integration was not confirmed; the CommunityToolkit Aspire Ollama integration was not researched.
- No Semantic Kernel end-of-support date was found.
- **ONNX Runtime GenAI and ML.NET** were not researched within the budget. A third-party article references ONNX Runtime for on-device AI in MAUI 10 [snippet] ([mobiletechlead](https://mobiletechlead.com/article/on-device-ai-dotnet-maui-10-onnx-runtime)), unverified.
- Ollama in .NET beyond the template's `OllamaApiClient` (that is, OllamaSharp) was not researched. The `OllamaSharp` package name is not verified here.
- The A2A protocol status in MAF after 1.0 was not verified.
- Package names for the MCP ASP.NET Core transport were not verified.

---

## Q3. Blazor + AI: streaming chat UIs, AI components (Microsoft and third-party), Smart Components, render modes

### Takeaway
Microsoft now has first-party **experimental** Blazor AI components (`Microsoft.AspNetCore.Components.AI`, needs the .NET 11 SDK) built on `IChatClient` and AG-UI. On .NET 10 today, the practical paths are:
- the aichatweb template's chat UI (Interactive Server)
- hand-rolled streaming with `IChatClient.GetStreamingResponseAsync` + SSE
- commercial or free component libraries: Telerik (Chat, AI Prompt, LLM Kit), Radzen (`RadzenAIChat` on MEAI), Syncfusion (Inline AI Assist)

### Cited Findings
- **Blazor AI components** (Daniel Roth, **2026-09-28**): **experimental**. Install the .NET 11 RC1+ SDK and add the prerelease package `Microsoft.AspNetCore.Components.AI`.
  - `ChatPage` provides a full chat UI: message list, input, streaming status and retry.
  - `UIAgent` wraps an MEAI `IChatClient`. `UIAgent<TState>` adds typed shared state.
  - For custom layouts: `AgentBoundary`, `MessageList`, `MessageInput`, `BlockRenderer<TBlock>`.
  - Supports human-in-the-loop approvals, frontend and backend tools, shared/predictive state, generative UI and reasoning summaries.
  - Sample: GitHub `danroth27/AgenticUI`.
  - [fetched] [devblogs ?p=60895](https://devblogs.microsoft.com/dotnet/?p=60895)
- In the official docs, `UIAgent` maps `IChatClient` streaming output (`TextContent`, `RichTextContent`, `FunctionCallContent`) to `ContentBlock` objects. Block types include `RichContentBlock`, `FunctionInvocationContentBlock`, `UIActionBlock`, `FunctionApprovalBlock` and `ActivityContentBlock`. [fetched] [ASP.NET Core 11 notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11)
- **AG-UI** is an event-based protocol that defines interaction events, not UI. The stable AG-UI .NET SDK's `AGUIChatClient` lets Blazor talk to remote agents. MAF agents are exposed with `MapAGUIServer`, and Aspire orchestrates the projects. [fetched] [devblogs ?p=60895](https://devblogs.microsoft.com/dotnet/?p=60895)
- **aichatweb template:** Blazor **Interactive Server** chat with rich formatting and citations, built on MEAI and VectorData. [fetched] [AI templates quickstart](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/ai-templates)
- **SSE for streaming (.NET 10):** `TypedResults.ServerSentEvents(...)` streams `SseItem<T>`. In .NET 11, OpenAPI documents an `itemSchema` for `text/event-stream`. [fetched] [ASP.NET Core 10 notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0); [ASP.NET Core 11 notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11)
- **Telerik UI for Blazor:**
  - Conversational UI: Chat, PromptBox, Inline AI Prompt, AI Prompt.
  - Grid with semantic search, AI data operations and an AI Column Assistant.
  - Chat connects to an `IChatClient`.
  - 2026 Q2 added WebMCP preview support. An **LLM Kit** for agent UIs was updated on Oct 1 2026.
  - Commercial.
  - [snippet] [Telerik AI components docs](https://www.telerik.com/blazor-ui/documentation/aicomponents); [LLM Kit](https://www.telerik.com/blazor-ui/documentation/components/llmkit/overview); [2026 Q2 roadmap](https://www.telerik.com/support/whats-new/blazor-ui/2026-q2)
- **Radzen Blazor:** `RadzenAIChat` is built on Microsoft.Extensions.AI, with streaming, conversation memory, tool calling, human-in-the-loop approvals and a `ToolCallTemplate`. [snippet] [Radzen AI chat demo](https://blazor.radzen.com/aichat); [Radzen blog](https://www.radzen.com/blog/add-ai-chat-to-your-blazor-apps-with-radzenaichat)
- **Syncfusion:** the 2026 Volume 2 release emphasizes AI-assisted editing, voice interaction and an Inline AI Assist component. [snippet] [Syncfusion blog](https://www.syncfusion.com/blogs/post/whats-new-in-blazor-2026-volume-2)

### Inferences
- **For a Blazor WebAssembly app**, never put provider API keys in the browser. Call your own ASP.NET Core Minimal API, which holds the `IChatClient`, and stream back over SSE or a fetch stream. Alternatively, expose a MAF agent over AG-UI and use `AGUIChatClient` client-side. This mirrors React → Express proxy patterns.
- **Version caveat:** `Microsoft.AspNetCore.Components.AI` is experimental and targets the .NET 11 SDK. Using it in a .NET 10 LTS app is likely not supported (unverified). Teach it as a preview lesson.
- **Licensing:** Radzen.Blazor's core components are commonly described as free/open-source, whereas Telerik and Syncfusion are commercial. This is general knowledge, not checked in this research; verify licensing before recommending.

### Gaps
- **Smart Components** (`SmartComboBox`, `SmartTextArea`, `SmartPaste`; Microsoft's 2024 experiment) were not researched within the budget. Their 2026 status is unknown, and they may be superseded by the Blazor AI components.
- Whether `Microsoft.AspNetCore.Components.AI` can run on net10.0 or in Blazor WebAssembly (vs Server only) is unverified.
- The current AG-UI .NET SDK package ID was not captured.
- Render-mode guidance specific to AI chat (Server vs WASM vs Auto) has no official source in this research.

---

## Q4. MAUI + AI: on-device AI, Blazor Hybrid, MAUI status and roadmap 2026, Copilot/agent tooling for MAUI

### Takeaway
MAUI's on-device AI story is **`Microsoft.Maui.Essentials.AI`** (experimental, in `dotnet/maui-labs`). It implements MEAI `IChatClient`/`IEmbeddingGenerator` over Apple Intelligence (iOS/macOS 26+) and Gemini Nano via Android AICore. There is a documented Agent Framework integration. MAUI itself is healthy in 2026: .NET 11 moved it to CoreCLR, and the experimental **MAUI DevFlow** lets coding agents drive a running app.

### Cited Findings
- **`Microsoft.Maui.Essentials.AI`** brings on-device AI to MAUI through MEAI by implementing `IChatClient` and `IEmbeddingGenerator` over each platform's built-in models. It is **preview/experimental**. Microsoft Learn also has an "Agent Framework integration" page for MAUI. [snippet] [Learn: Essentials.AI overview](https://learn.microsoft.com/en-us/dotnet/maui/ai/?view=net-maui-10.0); [Learn: MAUI + Agent Framework](https://learn.microsoft.com/en-us/dotnet/maui/ai/agent-framework?view=net-maui-10.0); [GitHub dotnet/maui-labs](https://github.com/dotnet/maui-labs); [source folder](https://github.com/dotnet/maui-labs/tree/main/src/AI/Microsoft.Maui.Essentials.AI)
- Platform support per the maui-labs README [snippet]:
  - iOS 26+, Mac Catalyst 26+ and macOS 26+: Apple Intelligence chat with tools and structured output. Needs supported hardware with Apple Intelligence enabled.
  - Android API 26+: Gemini Nano on AICore-capable devices.
  - Embeddings use Apple's NaturalLanguage framework; there are no Android embeddings.
  - Image input needs OS 27+.
  - **Conflict:** a secondary source says iOS 18.2+, versus 26+ in Microsoft's docs.
- Because the app depends only on `IChatClient`, a common pattern is to use Apple Intelligence when available and fall back to Ollama or a cloud model with no ViewModel changes. Keyed DI services give each agent its own `IChatClient`. [snippet] [mauiverse 2026-08](https://mauiverse.net/community-feed/2026/08/running-on-device-llms-in-dotnet-maui-with-microsoft-maui-essentials-ai/); [mauitutorials](https://mauitutorials.com/dotnet-maui-ai-on-device-chat-app-microsoft-extensions-ai/)
- **Windows on-device:** Foundry Local (GA) and Windows AI APIs, with Phi Silica being replaced by Aion Instruct by Jan 2027 (see Q2). [snippet] [Foundry on Windows blog 2026-11-13](https://devblogs.microsoft.com/foundry-on-windows/?p=140)
- **MAUI Blazor Hybrid (.NET 10):** `BlazorWebView` and `HybridWebView` can intercept web requests via `WebResourceRequested`, and HybridWebView gets initialization events modeled on `BlazorWebView`. [fetched] [MAUI 10 what's new](https://learn.microsoft.com/en-us/dotnet/maui/whats-new/dotnet-10)
- **MAUI + Aspire:** a service-defaults template gives OpenTelemetry and service discovery to a backend, for example an AI API. [fetched] [MAUI 10 what's new](https://learn.microsoft.com/en-us/dotnet/maui/whats-new/dotnet-10)
- **Roadmap and status:** In .NET 11, CoreCLR is the default MAUI runtime and Native AOT is opt-in (experimental on Android). XAML Incremental Hot Reload is preview. Compatibility packages were removed. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)
- **Agent tooling for MAUI:** **.NET MAUI DevFlow (experimental)** lets agents inspect a running app's visual tree, take screenshots and interact with the UI. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)

### Inferences
- **Recommended MAUI + AI pattern for the learner:** a MAUI Blazor Hybrid app that reuses Razor components from the Blazor WASM learning app. Register `IChatClient` in `MauiProgram.cs`: Essentials.AI on-device first, with a server or Ollama fallback. Everything goes through MEAI, so the same chat component works on web and mobile.
- On-device Apple Intelligence requires recent devices and OS 26+, so always implement a fallback.

### Gaps
- **Google ML Kit** bindings for MAUI (vision, translation, GenAI APIs) were not researched within the budget.
- The `Microsoft.Maui.Essentials.AI` NuGet package version and whether it is published to nuget.org or only buildable from maui-labs are unverified.
- Copilot-specific MAUI tooling beyond DevFlow (for example the dotnet/skills MAUI skills) was not checked in detail.

---

## Q5. Developer tooling: Visual Studio 2026, GitHub Copilot for .NET, upgrade/modernization, C# Dev Kit

### Takeaway
Visual Studio 2026 (GA Nov 2025, version line 18.x) is Copilot-centric throughout 2026:
- a GA testing agent for .NET (18.3, Feb 2026)
- cloud agent sessions (Apr 2026)
- a new Agent in preview (Jul 2026)
- Copilot Chat running on the GitHub Copilot SDK (18.12)
- GitHub Copilot modernization for .NET upgrades, with a ".NET Upgrade canvas" shown with .NET 11

VS Code + C# Dev Kit is the officially recommended alternative.

### Cited Findings
- **VS 2026 launch:** GA alongside .NET 10 in Nov 2025, with over 300 feature requests and 5,000 bug fixes. The IDE is decoupled from the .NET/C++ build tools, and adds deeper Copilot integration, adaptive paste and Profiler Agents. [snippet] [Neowin](https://www.neowin.net/news/microsoft-launches-visual-studio-2026-and-net-10-with-big-performance-improvements/); [The Register](https://www.theregister.com/2025/11/12/net_10_c_14_visual/)
- **18.3 (Feb 2026):** the Copilot testing agent for .NET is GA (natural-language prompts), and custom agents are first-class. [snippet] [VS blog 2026-02-24](https://devblogs.microsoft.com/visualstudio/visual-studio-february-update/); [GitHub changelog 2026-03-04](https://github.blog/changelog/2026-03-04-github-copilot-in-visual-studio-february-update/)
- **April 2026:** cloud agent sessions powered by the Copilot coding agent. [snippet] [VS blog 2026-04-28](https://devblogs.microsoft.com/visualstudio/visual-studio-april-update-cloud-agent-integration/)
- **June 2026 (18.7):** GitHub Copilot modernization for C++ is GA, and the post says the agent also handles .NET upgrades. [snippet] [C++ blog](https://devblogs.microsoft.com/cppblog/ghcp-modernization-available)
- **July 2026:** a new Agent in preview. **18.12:** Copilot Chat runs on the Microsoft/GitHub Copilot SDK; plan mode and chat export are still being ported. [snippet] [VS blog ?p=256713](https://devblogs.microsoft.com/visualstudio/?p=256713); [VS release notes](https://learn.microsoft.com/visualstudio/releases/2026/release-notes)
- **.NET 11 tooling:**
  - The **.NET Upgrade canvas** visualizes a GitHub Copilot upgrade session; walkthrough at https://devblogs.microsoft.com/dotnet/modernize-dotnet-in-github-copilot-app/
  - **dotnetup** (public preview) installs and updates SDKs and runtimes per user.
  - The post recommends an up-to-date **Visual Studio 2026** or **VS Code + C# Dev Kit**.
  - [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)
- **Aspire 13.1+** exposes an MCP server so AI coding agents can inspect a running app. [snippet] [Aspire 13.1](https://devblogs.microsoft.com/aspire/aspire-13-1-holiday-gift/)

### Inferences
- For a learner on macOS (this user's machine is a Mac), the realistic setup is **VS Code + C# Dev Kit + GitHub Copilot**, plus `dotnetup` or the official installers. Full Visual Studio 2026 is Windows-only; that is general knowledge, not checked in this research.
- Learning value: teach "AI-assisted .NET" as its own skill. That means Copilot agent mode, the dotnet/skills repo for coding agents, the Aspire MCP server, and MAUI DevFlow.

### Gaps
- I did not find an explicit statement that the **.NET** GitHub Copilot modernization agent is GA, as opposed to the C++ one.
- C# Dev Kit features and versions in 2026 were not researched within the budget.
- VS 2026 Nov 2026 (.NET 11 launch) update details were not opened. [snippet only] [VS blog 2026-11-10](https://devblogs.microsoft.com/visualstudio/?p=257637)

---

## Q6. MERN → .NET concept mapping

### Takeaway
Most MERN concepts have a direct .NET counterpart. The biggest mindset shifts are static typing (C# vs JS/TS), built-in dependency injection, and Blazor's render modes, which have no exact React equivalent. MongoDB stays usable through the official MongoDB EF Core provider.

### Cited Findings
- **Express route handlers → ASP.NET Core Minimal APIs:**
  - Built-in validation (`AddValidation()`).
  - SSE via `TypedResults.ServerSentEvents` (like `res.write` SSE in Express).
  - OpenAPI generation (like swagger-jsdoc).
  - [fetched] [ASP.NET Core 10 notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0)
- **Mongoose → EF Core**, or the **MongoDB EF Core provider** (`MongoDB.EntityFrameworkCore`, supports EF Core 10 / .NET 10, with Atlas Vector Search via `VectorSearch()`). [snippet] [GitHub mongo-efcore-provider](https://github.com/mongodb/mongo-efcore-provider); [Atlas vector search docs](https://www.mongodb.com/docs/entity-framework/current/interact-data/atlas-vector-search/)
- **React SPA → Blazor WebAssembly; Next.js SSR/RSC → Blazor static SSR + interactive render modes.** .NET 11 adds `CacheView`, TempData/Session parameters and client-side validation for static SSR. [fetched] [ASP.NET Core 11 notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11)
- **Vercel AI SDK / LangChain.js → Microsoft.Extensions.AI + Agent Framework; `@modelcontextprotocol/sdk` → `ModelContextProtocol`.** [fetched] [NuGet MEAI](https://www.nuget.org/packages/Microsoft.Extensions.AI); [NuGet Microsoft.Agents.AI](https://www.nuget.org/packages/Microsoft.Agents.AI)
- **React Native → .NET MAUI** (or MAUI Blazor Hybrid to reuse Razor components). [fetched] [MAUI 10 what's new](https://learn.microsoft.com/en-us/dotnet/maui/whats-new/dotnet-10)
- **docker-compose / Turborepo dev orchestration → Aspire AppHost** (telemetry dashboard, service discovery, AI integrations). [snippet] [Aspire 13.2](https://devblogs.microsoft.com/aspire/aspire-13-2-announcement/)
- **`node script.js` → `dotnet run app.cs`** (file-based apps; C# 14 adds directives, .NET 11 adds `#:include`). [fetched] [C# 14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14); [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)

### Inferences
Synthesis table. Rows without a citation above are standard equivalences from general knowledge, not individually sourced here.

| MERN / JS world | .NET world | Notes |
|---|---|---|
| Node.js runtime | .NET runtime (CoreCLR) | .NET 10 LTS / .NET 11 STS |
| npm / package.json | NuGet / .csproj `<PackageReference>` | `dotnet add package X` |
| npx / create-* | `dotnet new <template>` | `aichatweb`, `mcpserver`, `blazor`, `maui` |
| Express app + routes | Minimal APIs (`app.MapGet/MapPost`) | Middleware pipeline is similar in concept |
| Express middleware | ASP.NET Core middleware / endpoint filters | `[ShortCircuit]` in .NET 11 |
| Joi / Zod validation | DataAnnotations + `AddValidation()` | Async validation in .NET 11 |
| Mongoose models | EF Core `DbContext` + entity classes | MongoDB EF Core provider keeps Mongo |
| MongoDB Atlas Vector Search | `VectorSearch()` in Mongo EF provider / `Microsoft.Extensions.VectorData` | |
| React components (JSX) | Razor components (`.razor`) | `@code {}` ≈ component logic; `[Parameter]` ≈ props |
| useState / re-render | Component fields + `StateHasChanged()` | |
| React Context / Redux | Cascading parameters / DI-scoped state services | |
| Next.js SSR / streaming | Blazor static SSR + streaming rendering | Render modes: Static, Server, WebAssembly, Auto |
| React Router | Blazor `@page` routing + `NavigationManager` | `NotFoundPage` in .NET 10 |
| JWT / Passport.js | ASP.NET Core Identity / JwtBearer / passkeys | Passkeys built in from .NET 10 |
| Socket.IO | SignalR | |
| dotenv | `appsettings.json` + user-secrets + env vars | `dotnet user-secrets` (used by aichatweb) |
| Jest / Vitest | xUnit / MSTest + Microsoft.Testing.Platform | |
| Vercel AI SDK `streamText` | `IChatClient.GetStreamingResponseAsync` | |
| LangChain / LangGraph agents | Microsoft Agent Framework | |
| MCP TS SDK | `ModelContextProtocol` C# SDK | `dotnet new mcpserver` |
| React Native / Expo | .NET MAUI / MAUI Blazor Hybrid | |
| docker-compose for dev | Aspire AppHost | |
| i18next / react-intl | `IStringLocalizer` + `.resx`, `RequestLocalization` | RTL via `dir="rtl"` in layout (Arabic) |

### Gaps
- The Blazor localization/RTL best practices for Arabic in .NET 10 were not researched within the budget; that belongs to another track.

---

## Q7. Suggested learning order (MERN developer → ASP.NET Core, Blazor, MAUI + AI)

### Takeaway
Go from C# fundamentals to Minimal APIs and EF Core, then Blazor, then MEAI chat and RAG, then Agent Framework and MCP, and finish with MAUI plus on-device AI. Stay on .NET 10 LTS for builds and preview .NET 11 features as add-ons.

### Cited Findings
- .NET 10 is LTS to Nov 2028. .NET 11 is STS, and .NET 8/9 are out of support as of Nov 10 2026. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205)
- The aichatweb template combines Blazor, MEAI, VectorData and SQLite in one starter. [fetched] [AI templates quickstart](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/ai-templates)
- MAF is GA (1.x) and is the successor to SK. [fetched] [NuGet Microsoft.Agents.AI](https://www.nuget.org/packages/Microsoft.Agents.AI); [snippet] [migration guide](https://learn.microsoft.com/en-us/agent-framework/migration-guide/from-semantic-kernel)

### Inferences
Suggested order (my synthesis):
1. **C# 14 essentials for JS developers.** Types, records, nullable reference types, LINQ, async/await, DI, and C# 14 `field`, extension members and `?.=`. Use file-based apps (`dotnet run app.cs`) as the Node-style playground.
2. **ASP.NET Core Minimal APIs.** Routing, middleware, validation (`AddValidation`), OpenAPI 3.1, auth (JWT, Identity, passkeys), SSE.
3. **EF Core 10.** SQL Server or Postgres, then the MongoDB EF Core provider to reuse Mongo knowledge. Cover migrations and LINQ.
4. **Blazor (.NET 10).** Razor components, render modes (Static SSR / Server / WASM / Auto), forms and validation, `[PersistentState]`, JS interop, localization/RTL.
5. **Aspire.** Orchestrate API, Blazor and the database locally, and use the telemetry dashboard.
6. **Microsoft.Extensions.AI.** `IChatClient` with OpenAI, Anthropic or Ollama. Then streaming to Blazor, tool/function calling, middleware (caching, telemetry).
7. **RAG.** `IEmbeddingGenerator` + `Microsoft.Extensions.VectorData`. Dissect the `aichatweb` template.
8. **MCP.** Build a server with `dotnet new mcpserver` (C# SDK 2.x), then consume MCP tools from an agent.
9. **Microsoft Agent Framework.** Single agent, tools, memory, workflows and multi-agent orchestration. Then AG-UI and the experimental Blazor AI components (.NET 11 preview track).
10. **.NET MAUI + Blazor Hybrid.** Share Razor components. Add `Microsoft.Maui.Essentials.AI` for on-device chat with a cloud fallback.
11. **AI-assisted dev workflow.** Copilot agent mode, dotnet/skills, Aspire MCP, MAUI DevFlow, Copilot modernization.
12. **.NET 11 delta.** C# 15 unions, async validation, OpenAPI 3.2, EF Core 11 vector search, MAUI on CoreCLR.

### Gaps
- No official Microsoft "learning path for Node developers" was searched for; Microsoft Learn may have one.

---

## Q8. Practice project ideas

### Takeaway
Four projects cover the full stack: a RAG chat in Blazor (MEAI + VectorData), an MCP server in C#, an agentic Blazor UI over Agent Framework/AG-UI, and a MAUI Blazor Hybrid app with on-device AI and a fallback. Each maps to an official template or sample.

### Cited Findings
- **RAG chat starter:** `dotnet new aichatweb --provider ollama --vector-store local`. It ingests `wwwroot/Data` and gives cited answers; Ollama models default to `llama3.2` and `all-minilm`. [fetched] [AI templates quickstart](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/ai-templates)
- **MCP server:** `dotnet new mcpserver -o MyMcpServer`. [fetched] [.NET 11 GA post](https://devblogs.microsoft.com/dotnet/?p=61205). MCP C# SDK v2 is stateless HTTP by default. [snippet] [devblogs ?p=60488](https://devblogs.microsoft.com/dotnet/?p=60488)
- **Agentic UI sample:** `danroth27/AgenticUI`. It covers streaming, frontend and backend tools, human-in-the-loop, shared state and generative UI. [fetched] [devblogs ?p=60895](https://devblogs.microsoft.com/dotnet/?p=60895)
- **On-device MAUI chat:** `Microsoft.Maui.Essentials.AI` with an Ollama fallback via `IChatClient`. [snippet] [mauitutorials](https://mauitutorials.com/dotnet-maui-ai-on-device-chat-app-microsoft-extensions-ai/); [Learn Essentials.AI](https://learn.microsoft.com/en-us/dotnet/maui/ai/?view=net-maui-10.0)

### Inferences
Project list (my synthesis):
1. **"Ask My Notes" RAG chat (Blazor + MEAI + VectorData).**
   - Start from `aichatweb` with Ollama locally, then swap to OpenAI or Anthropic by changing only the `IChatClient` registration.
   - Stretch goals: MongoDB Atlas Vector Search via the Mongo EF provider, Arabic/English UI, streaming via SSE.
2. **Personal-tools MCP server (C#).**
   - Expose tools such as "search my learning notes" and "list today's trends" from the learning app's database. Use `dotnet new mcpserver`.
   - Connect it to Claude Desktop, VS Code Copilot or a MAF agent.
3. **Study-coach agent (Agent Framework).**
   - A MAF agent with tools (quiz generator, spaced-repetition scheduler) and a workflow (plan → quiz → review).
   - Expose it via AG-UI and render it with the experimental Blazor AI components on a .NET 11 branch.
4. **Pocket learning app (MAUI Blazor Hybrid).**
   - Reuse the Razor components from the Blazor WASM app.
   - Add on-device summarization with `Microsoft.Maui.Essentials.AI` (Apple Intelligence / Gemini Nano), with a server fallback. Use Aspire service defaults for telemetry.
5. **Mini "Express→Minimal API" port.** Re-implement an existing MERN CRUD API in Minimal APIs + EF Core (Mongo provider) with OpenAPI and validation, as a warm-up before the AI projects.

### Gaps
- None of these project ideas were validated against official Microsoft tutorials beyond the cited templates and samples.
