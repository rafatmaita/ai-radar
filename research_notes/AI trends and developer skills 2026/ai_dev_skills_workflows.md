# AI-era developer skills and new ways of building software (state as of 2026-12-20)

Scope: stack-agnostic. Research date 2026-12-20. Every claim has a source URL with its publication date where known. "Background" = material from before 2026 that still frames the current state. Items marked UNVERIFIED come from a single secondary source or from sources that disagree.

---

## 1. AI coding tools landscape in 2026: what the tools do and how developers use them

### Takeaway
By late 2026 the market has moved from autocomplete to **agents**: terminal or IDE agents that plan, edit many files, run tests and open pull requests, plus **cloud/background agents** that work from an issue without the developer watching. The main tools are Claude Code, GitHub Copilot (agent mode, coding agent, Agent HQ), OpenAI Codex, and Cursor. Google is folding its tools into Antigravity. Developers usually use 2 to 5 tools at once and rarely let an agent run fully on autopilot.

### Cited Findings
**Adoption and usage (Stack Overflow 2026 survey, published 2026-10-06, about 30,900 responses)**
- 83% of developers use AI tools at work, about the same as 2025. 73% use AI tools daily. 66% use AI agents and 63% use general chatbots. More than 60% use between 2 and 5 AI tools. 74% use Anthropic models and 74% use OpenAI models, with heavy overlap. — [Stack Overflow blog, "Tales from the 2026 Developer Survey results", 2026-10-06](https://stackoverflow.blog/2026/10/06/tales-from-the-2026-developer-survey-results/)
- AI orchestration tools named by respondents: LangChain first (30%), OpenAI Agents SDK second. — [Stack Overflow blog, 2026-10-06](https://stackoverflow.blog/2026/10/06/tales-from-the-2026-developer-survey-results/)
- Among coding-agent users, Claude Code was used by about 66% (65.5%) and GitHub Copilot by about 59% (58.7%). 73% of coding-agent users use them daily. — [Quartz, 2026-10](https://qz.com/stack-overflow-developer-survey-2026-ai-coding-tools); [Visual Studio Magazine, 2026-10-06](https://visualstudiomagazine.com/articles/2026/10/06/stack-overflow-2026-survey-vs-code-leads-visual-studio-takes-third.aspx). The primary blog post does NOT give per-tool percentages, so these figures come from secondary coverage and should be checked at [survey.stackoverflow.co/2026](https://survey.stackoverflow.co/2026).
- 63% say they rarely or never let agents run entirely on autopilot. This comes from a separate April 2026 Stack Overflow pulse survey, not the main survey. — [agenticweeklyhq summary, 2026](https://www.agenticweeklyhq.com/posts/stack-overflow-2026-survey-ai-coding-agents-what-developers-use) (secondary)
- Background (2025): in the 2025 survey only 31% used AI agents, 17% planned to, and 38% did not plan to. — [Stack Overflow blog, 2025-07-29](https://stackoverflow.blog/2025/07/29/developers-remain-willing-but-reluctant-to-use-ai-the-2025-developer-survey-results-are-here). Agent usage roughly doubled (31% to 66%) in one year.
- Background (GitHub Octoverse 2025, data Sep 2024 to Aug 2025): TypeScript became the most used language on GitHub in August 2025, a shift GitHub attributes partly to AI. Nearly 80% of new developers use Copilot in their first week. Coding agents created more than 1 million pull requests between May and September 2025. — [GitHub blog Octoverse, 2025-10-28](https://github.blog/news-insights/octoverse/octoverse-a-new-developer-joins-github-every-second-as-ai-leads-typescript-to-1/)

**GitHub Copilot: agent mode, coding agent, Agent HQ, mission control**
- GitHub "Agent HQ" (announced at Universe, October 2025) lets developers run third-party agents inside GitHub and VS Code. Claude (Anthropic) and OpenAI Codex became available in public preview for Copilot Pro+ and Enterprise users. — [GitHub blog, "Pick your agent: Use Claude and Codex on Agent HQ"](https://blog.github.com/news-insights/company-news/pick-your-agent-use-claude-and-codex-on-agent-hq/); public preview dated 2026-02-04 by [creati.ai, 2026-02-04](https://creati.ai/ai-news/2026-02-04/github-agent-hq-claude-codex-ai-integration/)
- "Mission control" is a single place to assign, steer and track several agents across GitHub, VS Code and Copilot CLI. Developers assign issues to Copilot, pick a custom agent, watch live session logs, steer mid-run and review the resulting PR. You can give the same task to Copilot, Claude and Codex and compare their solutions. — [GitHub blog, "How to orchestrate agents using mission control"](https://blog.github.com/ai-and-ml/github-copilot/how-to-orchestrate-agents-using-mission-control/); [GitHub blog, "Introducing Agent HQ"](https://blog.github.com/news-insights/company-news/welcome-home-agents/)

**Positioning across tools (secondary comparisons, December 2026)**
- Common view: Claude Code is the pick for terminal-driven work and has the most programmable harness (hooks, subagents, skills). Codex is often picked for cloud/delegated tasks. Cursor for in-editor work. Copilot for teams centered on GitHub, where every change should arrive as a PR. — [encore.dev, 2026](https://encore.dev/articles/best-ai-coding-agents); [firecrawl, 2026](https://www.firecrawl.dev/blog/best-ai-coding-agents); [dbggr.dev, 2026](https://dbggr.dev/articles/ai-coding-agents-compared/)
- Benchmark leaders conflict. One December 2026 roundup puts Copilot first on Terminal-Bench 4.1 (71.2%), then Claude Code (65.8%) and Codex (61.5%). — [morphllm, 2026-12](https://www.morphllm.com/ai-coding-agent). Another guide puts Codex CLI first (83.4%) and Claude Code second (78.9%). — [continuumcode.ai, 2026](https://continuumcode.ai/guides/ai-coding-agents/). CONFLICT: rankings depend on the benchmark version and model, so do not quote a single "winner".

**Google**
- Google shut down Gemini CLI for free, Pro and Ultra users on 2026-06-18. The replacement is the Antigravity CLI. — [automater.ai, 2026](https://automater.ai/intel/gemini-cli-antigravity/); [aibuilderclub, 2026](https://www.aibuilderclub.com/blog/google-kills-gemini-cli-june-18-2026). CONFLICT: another source says Gemini CLI v0.68.0 still shipped on 2026-11-10 for Code Assist license holders, so it may survive only for enterprise users. Treat as partially verified.
- Google's cloud coding agent Jules became read-only after 2026-11-11 and shuts down on 2026-12-31. Its lessons feed into Antigravity "remote agents" that run in Google-managed sandboxes. — [ashutoshai.com AI Compass, 2026-10-29](https://ashutoshai.com/ai-compass/2026/10/29/google-jules-turndown/); [datastudios, 2026](https://www.datastudios.org/post/google-jules-shutdown-december-31-read-only-november-11-antigravity); [thebeat.dev](https://thebeat.dev/deep-dives/google-shuts-down-jules/)

**Unverified December 2026 items (single secondary source)**
- Cursor's site now calls the product "Grok Build", and OpenAI released a new model on 2026-12-11 that Codex and Copilot adopted the same day. — [BeevR, 2026-12](https://beevr.ai/blog/ai-coding-agent-news-december-2026). UNVERIFIED: other sources still use the name "Cursor". Do not put this in the app without checking the vendor's own site.

### Inferences
- The developer's job is shifting from "writing every line" to **delegating, steering and reviewing** several agents, both local (terminal/IDE) and cloud (issue to PR).
- Tools change quickly (Gemini CLI to Antigravity, Jules shut down, possible Cursor rebrand). The app should teach **transferable concepts** (agent loop, context files, MCP, review discipline) rather than one vendor's UI, and should date-stamp each tool card.
- Multi-tool use (2 to 5 tools) is normal, so open standards (AGENTS.md, MCP, Agent Skills) matter more than loyalty to one tool.

### Gaps
- I did not fetch primary vendor docs for Claude Code (background agents, skills, plugins), OpenAI Codex (cloud), Cursor, Windsurf or JetBrains AI (Junie) for December 2026. Their current feature lists are not verified here.
- Windsurf's 2026 status (after its 2025 ownership changes) was not researched.
- Pricing was not verified. Sources disagree.

---

## 2. Emerging practices: the new ways of building (before AI vs now)

### Takeaway
The craft has moved from prompt tricks to **context engineering** and **harness engineering**: giving agents the right instructions, specs, tools and feedback loops, then **sandboxing** them and **reviewing** their output. Spec-driven development is real but still maturing. Thoughtworks warns about documentation sprawl and "human in the loop theater". AGENTS.md and MCP are now open standards under the Linux Foundation.

### Cited Findings
**Standards: AGENTS.md, MCP, (Agent Skills)**
- The Agentic AI Foundation (AAIF) was formed under the Linux Foundation on 2025-12-09, co-founded by OpenAI, Anthropic and Block, with support from Google, Microsoft, AWS, Bloomberg and Cloudflare. Founding projects: MCP (Anthropic), AGENTS.md (OpenAI) and goose (Block). — [Linux Foundation press release, 2025-12-09](https://www.linuxfoundation.org/press/linux-foundation-announces-the-formation-of-the-agentic-ai-foundation); [InfoQ, 2025-12](https://www.infoq.com/news/2025/12/agentic-ai-foundation)
- AGENTS.md (released by OpenAI in August 2025) is a "README for agents": a project guidance file adopted by more than 60,000 open-source projects and supported by Amp, Codex, Cursor, Devin, Gemini CLI, GitHub Copilot and VS Code. — [Linux Foundation press release, 2025-12-09](https://www.linuxfoundation.org/press/linux-foundation-announces-the-formation-of-the-agentic-ai-foundation)
- Agent Skills (SKILL.md) is described as an open standard at agentskills.io. — [DEV Community, 2026](https://dev.to/ialijr/top-ai-agent-standards-to-know-in-2026-31gm). UNVERIFIED (secondary source only; governance not confirmed).

**Thoughtworks Technology Radar**
- Vol. 33 (2025-11-05), background: themes were AI coding workflows across the whole value chain, agents boosted by MCP, infrastructure orchestration for AI, and AI antipatterns. It shows consolidation around **context engineering** (e.g., AGENTS.md) and MCP, compared with Vol. 32's focus on RAG and prompt engineering. — [Thoughtworks news, 2025-11-05](https://www.thoughtworks.com/about-us/news/2025/thoughtworks-tech-radar-33-rapid-ai); [Thoughtworks podcast on Vol. 33 themes](https://www.thoughtworks.com/en-us/insights/podcasts/technology-podcasts/themes-technology-radar-33)
- Vol. 35 (2026-11-04), current: as agents take on longer tasks, the hard problems move from the model to the system around it, which means securing the agent's environment, controlling access, keeping real human oversight and managing cost. **Agent sandboxing** and **threat modeling** are in Adopt. Named practices: **harness engineering** (treat the agent's prompts, tools, memory, guardrails and feedback loops as a versioned product with owners), **parallel agent sessions**, **unattended overnight builds**, **review-capacity assessment** (check that human review can keep up before scaling agents), open-weight models, deliberate model selection, and cost controls. Antipatterns: **"human in the loop theater"** (approval as ritual) and **defaulting to a frontier model for every task**. — [Thoughtworks press release, 2026-11-04](https://www.thoughtworks.com/en-us/about-us/news/2026/thoughtworks-technology-radar-highlights-stronger-controls); [Vol. 35 PDF](https://www.thoughtworks.com/content/dam/thoughtworks/documents/radar/2026/11/tr_technology_radar_vol_35_en.pdf)
- Vol. 35 on spec-driven development: **OpenSpec** moved to Trial as a lightweight SDD framework that works with any coding agent and suits brownfield code. Teams report more predictable agent output and fewer unintended changes than with bare prompting. **AI-driven documentation sprawl** (large volumes of Markdown from tools such as Spec Kit or BMAD) is under "Proceed with caution". Agents need sandboxed execution, work specified up front, and feedback sensors so they can correct themselves. — [Thoughtworks Radar Tools page](https://www.thoughtworks.com/en-us/radar/tools); [Thoughtworks Radar Techniques page](https://www.thoughtworks.com/radar/techniques); [onext.es summary of Radar 35, 2026-11](https://www.onext.es/en/insights/thoughtworks-radar-35-what-to-adopt-agents/) (secondary)
- The Vol. 35 themes podcast warns against handing too much of your own decision-making to agents, especially through heavyweight agent methodology frameworks. — [Thoughtworks podcast, Themes in Vol. 35, 2026-11](https://www.thoughtworks.com/en-us/insights/podcasts/technology-podcasts/themes-technology-radar-vol-35)

**Spec-driven development (SDD)**
- Birgitta Böckeler (Thoughtworks, on martinfowler.com) defines SDD as writing a spec before the AI writes code, with the spec as the shared source of truth. She describes three levels: **spec-first, spec-anchored, spec-as-source**, and says the definition is still in flux. She compares three tools. **Kiro** (AWS, IDE plus CLI) runs a requirements, design, tasks flow. GitHub **Spec Kit** uses a "constitution" of fixed principles and a four-phase process, and works with about 30 coding agents. **Tessl** treats specs, not code, as the main artifact. Critique: these workflows can be elaborate and produce spec files that are hard to review. — [martinfowler.com, "Understanding Spec-Driven-Development: Kiro, spec-kit, and Tessl" (2025-10, background)](https://www.martinfowler.com/articles/exploring-gen-ai/sdd-3-tools.html); [Thoughtworks Radar: spec-driven development](https://www.thoughtworks.com/radar/techniques/spec-driven-development)

**Verification, review and bottlenecks**
- DORA 2026 ROI report: AI is an "amplifier". It names a **"verification tax"**, the mental effort of iterating on prompts and auditing AI code that looks very similar to correct code. It also describes a **J-curve**: productivity dips early, then gains. — [InfoQ, 2026-05](https://www.infoq.com/news/2026/05/dora-roi-ai-assisted-dev-report/); [ingenire summary, 2026](https://ingenire.com/blog/dora-2026-ai-amplifier). Primary: [dora.dev/ai](https://dora.dev/ai) (not opened in this session).
- Reported in DORA 2026 commentary: AI roughly doubled merged PRs but added about 91% to review time, and cut delivery stability by 7.2%. — [ajayk.sh, 2026](https://www.ajayk.sh/blog/devops-still-matters-ai-era-dora-2026/). UNVERIFIED (blog figures; check against dora.dev).
- Stack Overflow 2026: the top friction points are "almost-right" code, then security concerns. The top AI-caused disruption is "plausible but wrong code". — [Stack Overflow blog, 2026-10-06](https://stackoverflow.blog/2026/10/06/tales-from-the-2026-developer-survey-results/)
- METR found that time tracking breaks down when developers run several agents at once. This is evidence that parallel-agent workflows are already common among experienced open-source developers. — [METR, 2026-02-24](https://metr.org/blog/2026-02-24-uplift-update/)

### Inferences
**"Before AI vs now" table for the app (synthesized from the findings above):**

| Practice | Before AI (to about 2022) | Now (late 2026) |
|---|---|---|
| Writing code | Developer types most code, with IDE autocomplete | Developer describes intent, an agent plans and edits many files, and the developer reviews diffs ([SO 2026](https://stackoverflow.blog/2026/10/06/tales-from-the-2026-developer-survey-results/)) |
| Planning | Tickets and loose notes | **Plan-then-execute**: ask the agent for a plan, approve it, then let it run. **Spec-driven development** with Spec Kit, Kiro or OpenSpec ([Fowler](https://www.martinfowler.com/articles/exploring-gen-ai/sdd-3-tools.html), [Radar 35](https://www.thoughtworks.com/en-us/radar/tools)) |
| Project knowledge | README and tribal knowledge | **Context engineering**: AGENTS.md or CLAUDE.md, skills, MCP connections to docs and data ([AAIF](https://www.linuxfoundation.org/press/linux-foundation-announces-the-formation-of-the-agentic-ai-foundation), [Radar 33](https://www.thoughtworks.com/about-us/news/2025/thoughtworks-tech-radar-33-rapid-ai)) |
| Prompting | n/a | From "prompt engineering" tricks to designing the **whole harness** (tools, memory, guardrails, feedback loops) ([Radar 35](https://www.thoughtworks.com/en-us/about-us/news/2026/thoughtworks-technology-radar-highlights-stronger-controls)) |
| Testing | Developer writes tests after or before code | **TDD with agents**: tests act as the agent's "feedback sensor". The agent runs tests and fixes failures in a loop ([Radar 35 summary](https://www.onext.es/en/insights/thoughtworks-radar-35-what-to-adopt-agents/)) |
| Working on tasks | One task at a time | **Parallel agent sessions**, **background/cloud agents** working from an issue to a PR, and overnight runs ([Radar 35](https://www.thoughtworks.com/en-us/about-us/news/2026/thoughtworks-technology-radar-highlights-stronger-controls), [GitHub mission control](https://blog.github.com/ai-and-ml/github-copilot/how-to-orchestrate-agents-using-mission-control/)) |
| Code review | Human peer review | AI pre-review plus human review. Review capacity is now the bottleneck, so measure it before scaling agents ([Radar 35](https://www.thoughtworks.com/en-us/about-us/news/2026/thoughtworks-technology-radar-highlights-stronger-controls), [DORA 2026](https://www.infoq.com/news/2026/05/dora-roi-ai-assisted-dev-report/)) |
| Safety of the dev environment | Developer's own machine | **Agent sandboxing** (Adopt), least-privilege tokens, threat modeling of agents ([Radar 35](https://www.thoughtworks.com/en-us/about-us/news/2026/thoughtworks-technology-radar-highlights-stronger-controls)) |
| Model choice | n/a | Choose the model per task by cost, privacy and quality. Do not default to a frontier model ([Radar 35](https://www.thoughtworks.com/en-us/about-us/news/2026/thoughtworks-technology-radar-highlights-stronger-controls)) |
| Prototyping | Hand-built mockups | "Vibe coding" and rapid prototyping tools (e.g., v0) for throwaway prototypes. Disciplined engineering (specs, tests, review) for production ([Radar 33 webinar](https://www.thoughtworks.com/about-us/events/webinars/technology-radar-vol-33---ai-platforms-edition)) |
| Multi-agent | n/a | Assigning the same task to several agents and comparing results. Orchestrator and subagent patterns ([GitHub Agent HQ](https://blog.github.com/news-insights/company-news/welcome-home-agents/)) |

- "Vibe coding" versus disciplined AI-assisted engineering: the evidence (trust only when verifiable, "almost-right" code as top friction, the verification tax, the instability finding) supports teaching vibe coding as fine for prototypes and personal tools, but **not** for production code without specs, tests and review. This is my synthesis. I did not fetch a primary definition source for "vibe coding" in this session.

### Gaps
- No primary source fetched for GitHub Spec Kit's current (December 2026) version, or for Claude Code's or Codex's documentation on plan mode, subagents and hooks.
- The full list of the 11 Adopt items in Radar Vol. 35 is not captured. The PDF was not opened.
- No 2026 primary source was fetched for "AI code review" tools (Copilot code review, CodeRabbit, etc.) or for adoption rates.

---

## 3. Skills for building AI features into apps (and skills by level)

### Takeaway
To build AI features, developers need a stack of skills: calling LLM APIs with structured output and tool calling, then RAG (embeddings, vector search), MCP servers, evals, guardrails, observability and cost control. Industry focus has moved from RAG and prompt engineering (2024–25) toward agents, MCP, context and harness engineering, evals and cost control (2026).

### Cited Findings
- Radar Vol. 32 to Vol. 33 shift: from RAG and prompt engineering toward context engineering, MCP and agentic systems. — [Thoughtworks news, 2025-11-05](https://www.thoughtworks.com/about-us/news/2025/thoughtworks-tech-radar-33-rapid-ai)
- Radar Vol. 35: harness engineering (prompts, tools, memory, guardrails, feedback loops treated as a product that is evaluated, secured and maintained). Deliberate model selection by task, cost and privacy. Open-weight models deployed in-house. Cost controls such as routing, batching and scheduling. — [Thoughtworks, 2026-11-04](https://www.thoughtworks.com/en-us/about-us/news/2026/thoughtworks-technology-radar-highlights-stronger-controls)
- MCP is the cross-vendor standard for connecting AI systems to tools and data, now governed by AAIF. — [Linux Foundation, 2025-12-09](https://www.linuxfoundation.org/press/linux-foundation-announces-the-formation-of-the-agentic-ai-foundation)
- Cost awareness is now part of daily work: 38% of developers change prompts because of cost, 33% monitor their own AI usage, and 6% switched tools because of cost. 75% change prompts for quality. — [Stack Overflow blog, 2026-10-06](https://stackoverflow.blog/2026/10/06/tales-from-the-2026-developer-survey-results/)
- Orchestration frameworks used: LangChain (30%), OpenAI Agents SDK (second). — [Stack Overflow blog, 2026-10-06](https://stackoverflow.blog/2026/10/06/tales-from-the-2026-developer-survey-results/)
- 51% of developers use AI tools to learn to code for AI, and 53% to learn to code in general. 79% say source attribution is important when judging AI answers, which is relevant for RAG with citations. — [Stack Overflow blog, 2026-10-06](https://stackoverflow.blog/2026/10/06/tales-from-the-2026-developer-survey-results/)
- The OWASP LLM Top 10 2026 includes "Vector and Embedding Weaknesses" (LLM09), "Unbounded Consumption" (LLM06) and "Improper Output Handling" (LLM10). These are the security skills that go with RAG, cost control and output validation. — [OWASP GenAI LLM Top 10 GitHub README, 2026-08-04](https://raw.githubusercontent.com/GenAI-Security-Project/GenAI-LLM-Top10/main/README.md)
- Microsoft "AI Agents for Beginners" now teaches production-ready agents with the Microsoft Agent Framework (MAF), the successor stack to Semantic Kernel and AutoGen, which matters for .NET developers. — [github.com/microsoft/ai-agents-for-beginners](https://github.com/microsoft/ai-agents-for-beginners); [Microsoft devblogs, Agent Framework](https://devblogs.microsoft.com/agent-framework/ai-agents-for-beginners-course-10-lessons-teaching-you-how-to-start-building-ai-agents/)

### Inferences
**Proposed skills ladder for the app (my synthesis from the sources above and sections 2 and 4; ordering is editorial):**

*Beginner — "use AI well as a developer"*
1. Daily use of an AI coding assistant or agent (chat, inline edits, agent mode) in your IDE or terminal.
2. Clear prompting: give goal, context, constraints and examples. Ask for a plan before code.
3. **Verify everything**: read diffs, run code and tests, check that suggested packages exist (see slopsquatting, section 4).
4. Write a basic **AGENTS.md / CLAUDE.md** (build commands, conventions, do/don't rules).
5. Call an LLM API from your app: chat completion, streaming, **structured output (JSON schema)**, API key handling with env vars and secrets managers.
6. Basic security hygiene: never paste secrets into prompts, know what prompt injection is.

*Intermediate — "build AI features and steer agents"*
1. **Plan-then-execute** and **spec-driven development** (Spec Kit, Kiro, OpenSpec) for features of medium size.
2. **TDD with agents**: write or approve tests first so the agent has a feedback loop.
3. **Tool/function calling**: define tools with schemas and handle the tool loop.
4. **RAG**: chunking, **embeddings**, vector databases or vector indexes, hybrid search, reranking, citations.
5. **MCP**: use existing MCP servers in your agent, then build a simple MCP server for your own API or database.
6. **Evals**: build a small test set of prompts and expected behavior, use LLM-as-judge with care, and run evals in CI.
7. AI-assisted **code review** and PR workflows with coding agents (issue to PR).
8. Cost and latency basics: model choice per task, prompt caching, token budgets, streaming.

*Advanced — "own the harness and the risk"*
1. **Context and harness engineering**: skills, subagents, hooks, memory, and versioned agent configuration ([Radar 35](https://www.thoughtworks.com/en-us/about-us/news/2026/thoughtworks-technology-radar-highlights-stronger-controls)).
2. **Multi-agent orchestration**: parallel sessions, background and cloud agents, orchestrator and subagent patterns, reviewing and merging their output.
3. **Agent security**: sandboxing, least-privilege identities, threat modeling against the OWASP LLM 2026 and Agentic (ASI) Top 10s, defenses against prompt injection.
4. **Guardrails**: input and output filtering, output validation, human approval for risky tools (without "approval theater").
5. **Observability**: tracing of LLM and agent calls (e.g., OpenTelemetry GenAI conventions), monitoring cost, latency and quality drift.
6. **Cost and latency optimization**: model routing and small or open-weight models, batching, caching ([Radar 35](https://www.thoughtworks.com/en-us/about-us/news/2026/thoughtworks-technology-radar-highlights-stronger-controls)).
7. **Fine-tuning vs RAG vs prompting** as decisions: default to prompting plus RAG plus tools. Fine-tune only for stable style or format, or for latency and cost at scale (standard industry guidance; no 2026 primary source fetched).
8. Measuring impact on your team: DORA metrics plus review capacity and the "verification tax" ([DORA 2026](https://www.infoq.com/news/2026/05/dora-roi-ai-assisted-dev-report/)).

### Gaps
- I did not fetch 2026 primary docs on evals tooling, LLM observability standards (OpenTelemetry GenAI semantic conventions status), vector database market share, or fine-tuning vs RAG guidance. Items in the ladder that mention these are editorial, not sourced claims.
- No hiring or job-posting data on which AI skills employers ask for was gathered.

---

## 4. Security risks of AI-assisted development and the OWASP Top 10s

### Takeaway
The current lists are the **OWASP Top 10 for LLM Applications 2026** (released 2026-08-04, first edition informed by real incidents) and the **OWASP Top 10 for Agentic Applications 2026** (released 2025-12-09). Prompt injection is still number 1. Excessive agency rose to number 3. Developers using AI also face supply-chain risk from **hallucinated packages ("slopsquatting")**, plus secret leakage and insecure "almost-right" code.

### Cited Findings
- **OWASP Top 10 for LLM Applications 2026** (published 2026-08-04): LLM01 Prompt Injection; LLM02 Sensitive Information Disclosure; LLM03 Excessive Agency; LLM04 Supply Chain; LLM05 Data and Model Poisoning; LLM06 Unbounded Consumption; LLM07 Misinformation; LLM08 Hidden Context Exposure; LLM09 Vector and Embedding Weaknesses; LLM10 Improper Output Handling. — [OWASP GenAI LLM Top 10 GitHub README](https://raw.githubusercontent.com/GenAI-Security-Project/GenAI-LLM-Top10/main/README.md); [Help Net Security, 2026-08-06](https://www.helpnetsecurity.com/2026/08/06/owasp-2026-llm-top-10-released/)
- The 2026 edition is the first one shaped by real-world incident data, not only community vote. OWASP recommends using it together with the Agentic Top 10. — [Invicti, 2026](https://www.invicti.com/blog/web-security/owasp-llm-top-10-2026-whats-new); [Cloud Security Alliance, 2026](https://cloudsecurityalliance.org/articles/the-owasp-top-10-for-llm-applications-2026-what-changed-and-why-it-matters)
- Background: the 2025 edition order (from my training knowledge, not re-fetched) was LLM01 Prompt Injection, LLM02 Sensitive Information Disclosure, LLM03 Supply Chain, LLM04 Data and Model Poisoning, LLM05 Improper Output Handling, LLM06 Excessive Agency, LLM07 System Prompt Leakage, LLM08 Vector and Embedding Weaknesses, LLM09 Misinformation, LLM10 Unbounded Consumption. In 2026, "System Prompt Leakage" appears to be replaced or broadened by "Hidden Context Exposure". UNVERIFIED mapping. Check the [OWASP site](https://genai.owasp.org/).
- **OWASP Top 10 for Agentic Applications 2026** (published 2025-12-09): ASI01 Agent Goal Hijack; ASI02 Tool Misuse; ASI03 Identity & Privilege Abuse; ASI04 Agentic Supply Chain Vulnerabilities; ASI05 Unexpected Code Execution; ASI06 Memory & Context Poisoning; ASI07 Insecure Inter-Agent Communication; ASI08 Cascading Failures; ASI09 Human-Agent Trust Exploitation; ASI10 Rogue Agents. — [OWASP GenAI, 2025-12-09](https://genai.owasp.org/2025/12/09/owasp-top-10-for-agentic-applications-the-benchmark-for-agentic-security-in-the-age-of-autonomous-ai/)
- **Hallucinated packages / slopsquatting**: the USENIX Security 2025 study tested 16 code LLMs and found 205,474 unique fake package names. The hallucination rate averaged at least 5.2% for commercial models and 21.7% for open-source models (19.7% overall in the preprint). 58% of hallucinated names repeated within 10 runs, so attackers can predict and register them. Caveat: most names came from directly asking what to install, and real installs were not measured. — [arXiv 2406.10279 (USENIX Security 2025)](https://arxiv.org/html/2406.10279v3); [Socket blog](https://socket.dev/blog/slopsquatting-how-ai-hallucinations-are-fueling-a-new-class-of-supply-chain-attacks)
- A Socket follow-up (not peer-reviewed) on five frontier models found 53 unregistered package names on PyPI and npm that could be slopsquatted. There is no evidence that any were registered maliciously. — [Socket blog](https://socket.dev/blog/slopsquatting-targets-across-frontier-llms)
- Thoughtworks Radar 35 puts **agent sandboxing** and **threat modeling** in Adopt, and warns of "human in the loop theater". — [Thoughtworks, 2026-11-04](https://www.thoughtworks.com/en-us/about-us/news/2026/thoughtworks-technology-radar-highlights-stronger-controls)
- Developers' own concerns: security is the second-largest friction point with AI tools in 2026 ([Stack Overflow blog, 2026-10-06](https://stackoverflow.blog/2026/10/06/tales-from-the-2026-developer-survey-results/)). In 2025, 81% had security or privacy concerns about AI agents ([Stack Overflow blog, 2025-07-29](https://stackoverflow.blog/2025/07/29/developers-remain-willing-but-reluctant-to-use-ai-the-2025-developer-survey-results-are-here)).
- A March 2026 vulnerability in Codex's GitHub integration was reported and patched. — [codex.danielvaughan.com, 2026-03-28](https://codex.danielvaughan.com/2026/03/28/codex-github-copilot-coding-agent-issue-assignment/). UNVERIFIED detail (secondary blog).

### Inferences
- Practical checklist for the app: verify that every dependency exists and is the real one (lockfiles, registry checks, tools such as Socket). Keep secrets out of prompts and repos, and use secret scanning. Run agents in sandboxes or containers with least-privilege tokens. Treat any text the agent reads (issues, web pages, READMEs, MCP tool results) as untrusted input that may contain prompt injection. Require human review of diffs for security-sensitive code. Add rate and cost limits (Unbounded Consumption).
- For MERN and ASP.NET developers building AI features, the most relevant 2026 items are LLM01 (injection through user content and RAG documents), LLM03 (excessive agency: tools with write access), LLM09 (vector store access control), and LLM10 (rendering LLM output as HTML or SQL without sanitizing it).

### Gaps
- No 2026 primary data was found on how often AI-generated code contains vulnerabilities (e.g., Veracode or GitClear 2026 reports were not fetched).
- No incident data on secrets leaked through AI tools was gathered.

---

## 5. Data on productivity and quality

### Takeaway
The evidence is mixed and depends on context. Usage is close to universal and developers feel faster, but controlled measurement is hard. METR's 2025 RCT found a 19% **slowdown** for experienced open-source developers. Its 2026 follow-up suggests a likely speedup but calls its own numbers unreliable. DORA says AI is an **amplifier**: throughput goes up, stability suffers, and gains depend on strong engineering foundations. Trust stays conditional.

### Cited Findings
**METR**
- Original RCT (data Feb–Jun 2025, published 2025-07-10, background): experienced open-source developers took about 19% longer with AI tools (CI +2% to +39%), while believing they were faster. — [METR, 2025-07-10](https://metr.org/blog/2025-07-10-early-2025-ai-experienced-os-dev-study/); [arXiv 2507.09089](https://arxiv.org/pdf/2507.09089)
- Follow-up (late 2025 data, published 2026-02-24): 57 developers, 143 repositories, 800+ tasks. Returning developers showed about 18% speedup (CI −38% to +9%, expressed as time change). New recruits showed about 4% speedup (CI −15% to +9%). METR says selection bias is strong (developers refused to work without AI, and 30–50% skipped tasks they did not want to do without AI), so the estimate is "a poor proxy" and probably a lower bound. METR believes developers likely got faster between early 2025 and early 2026, and is redesigning the study. — [METR, 2026-02-24](https://metr.org/blog/2026-02-24-uplift-update/)

**DORA**
- 2025 State of AI-assisted Software Development (published 2025-09-23, about 5,000 respondents): about 90% use AI at work (+14 points), with heavy reliance by many. AI adoption is now linked to **higher throughput** but still to **higher instability**. AI is an amplifier of good and bad organizational traits. Loosely coupled architectures and fast feedback loops get the gains. The report introduces the **DORA AI Capabilities Model** (seven capabilities) and seven team profiles. — [Google blog, 2025-09](https://blog.google/technology/developers/dora-report-2025/); [dora.dev report](https://dora.dev/dora-report-2025/); [Google Research](https://research.google/pubs/dora-2025-state-of-ai-assisted-software-development-report/)
- About 30% have little or no trust in AI-generated code. — secondary summary of DORA 2025 ([TechRepublic](https://www.techrepublic.com/article/news-dora-ai-report-2025/)); not checked against the PDF.
- The seven AI capabilities (from training knowledge, not re-verified): clear and communicated AI stance; healthy data ecosystems; AI-accessible internal data; strong version control practices; working in small batches; user-centric focus; quality internal platforms. — [DORA 2025 PDF](https://services.google.com/fh/files/misc/2025_state_of_ai_assisted_software_development.pdf). UNVERIFIED wording.
- DORA 2026 "ROI of AI-Assisted Software Development" (a model-based report, not a new survey; dated February or April 2026 depending on source): introduces the J-curve (early dip, then gains), the "verification tax", and an illustrative example of 39% ROI with about 8 months payback. These are illustrative, not measured. — [InfoQ, 2026-05](https://www.infoq.com/news/2026/05/dora-roi-ai-assisted-dev-report/); [makemeacto critique](https://makemeacto.cc/p/what-should-one-think-of-the-2026). CONFLICT on publication date.

**Stack Overflow**
- 2026: 48% trust AI output only when they can verify it, and about 7% trust it for many tasks and decisions. Top friction is "almost-right" code. 45% use AI answers that are "good enough to move forward" without extra verification. 51% use AI for documenting code. — [Stack Overflow blog, 2026-10-06](https://stackoverflow.blog/2026/10/06/tales-from-the-2026-developer-survey-results/)
- 2025 (background): trust fell to about 29–33% (outlets differ), and 46% actively distrusted AI accuracy. 69% of agent users said agents increased productivity, but only 38% said they improved code quality. — [Stack Overflow blog, 2025-07-29](https://stackoverflow.blog/2025/07/29/developers-remain-willing-but-reluctant-to-use-ai-the-2025-developer-survey-results-are-here); [Stack Overflow press release](https://stackoverflow.co/company/press/archive/stack-overflow-2025-developer-survey/)

**GitHub**
- Octoverse 2025: more than 1 million PRs created by coding agents (May–Sep 2025). Nearly 80% of new developers use Copilot in week 1. — [GitHub blog, 2025-10-28](https://github.blog/news-insights/octoverse/octoverse-a-new-developer-joins-github-every-second-as-ai-leads-typescript-to-1/)

### Inferences
- Message for the app: AI makes **individuals** faster at producing code. Whether **teams** ship better software depends on tests, small batches, review capacity and platform quality. The "verification tax" and review bottleneck are the new constraints, so skill in reviewing, testing and specifying is worth more than ever.
- Self-reported productivity overstates gains (METR 2025). Measure your own results with real metrics.

### Gaps
- No DORA 2026 annual survey (separate from the ROI report) was confirmed. It may not exist yet, or I did not find it.
- No GitHub Octoverse 2026 data was gathered (it was likely released in October or November 2026, but not checked).
- METR's May 2026 AI usage survey (349 technical workers) was seen only in secondary coverage. — [METR, 2026-05-11](https://metr.org/blog/2026-05-11-ai-usage-survey/) (not opened)

---

## 6. Best free learning resources

### Takeaway
Strong free, official options exist from Anthropic (Anthropic Academy, plus 10 courses on Coursera), Microsoft (Generative AI for Beginners, AI Agents for Beginners, MCP for Beginners, all on GitHub), DeepLearning.AI short courses, and Hugging Face courses. Course counts change often, so the app should link to the catalogs, not to fixed counts.

### Cited Findings
- **Anthropic Academy** (Skilljar) launched 2026-03-02. It is free with completion certificates. Developer path: Claude 101, then Claude Code 101, then Claude Code in Action (also courses on the API, MCP and agent skills). Course count is 17 (May 2026) or 21 (July 2026) depending on source. — [Analytics Vidhya, 2026-03](https://www.analyticsvidhya.com/blog/2026/03/free-anthropic-ai-courses-with-certificates/); [DataCamp, 2026](https://www.datacamp.com/blog/best-claude-courses); [DEV Community, 2026](https://dev.to/devtoolpicks/anthropic-academy-which-free-ai-courses-are-worth-taking-for-indie-hackers-in-2026-1ol3). Counts are secondary, so check the catalog at anthropic.skilljar.com.
- **Anthropic on Coursera**: 10 free courses at launch, with more added monthly. — [Coursera blog](https://blog.coursera.org/10-free-anthropic-ai-courses-launch-today-on-coursera-with-more-coming-each-month-to-help-learners-stay-current/)
- **Microsoft AI Agents for Beginners**: about 10+ lessons, production agents with the Microsoft Agent Framework, translated into many languages (useful for Arabic learners if Arabic is among them; not verified). — [github.com/microsoft/ai-agents-for-beginners](https://github.com/microsoft/ai-agents-for-beginners); [microsoft.github.io/ai-agents-for-beginners](https://microsoft.github.io/ai-agents-for-beginners)
- **Microsoft Generative AI for Beginners** (18–21 lessons, count varies by version) is the recommended prerequisite. **MCP for Beginners** is a companion Microsoft course. — [Microsoft devblogs](https://devblogs.microsoft.com/agent-framework/ai-agents-for-beginners-course-10-lessons-teaching-you-how-to-start-building-ai-agents/); [Microsoft Tech Community](https://techcommunity.microsoft.com/tag/course)
- Thoughtworks Radar (free, twice a year) and Birgitta Böckeler's "Exploring Gen AI" series on martinfowler.com are good free reading for practices. — [Thoughtworks Radar](https://www.thoughtworks.com/radar); [martinfowler.com Exploring Gen AI](https://www.martinfowler.com/articles/exploring-gen-ai/sdd-3-tools.html)
- The OWASP GenAI Security Project (free lists and guides) is the reference for security. — [genai.owasp.org](https://genai.owasp.org/)

### Inferences
- A suggested free learning path for the app: (1) Anthropic Claude Code 101 or a GitHub Copilot tutorial, for daily agent use. (2) Microsoft Generative AI for Beginners, for API, RAG and embeddings basics. (3) MCP for Beginners and Anthropic's MCP course, for tools. (4) Microsoft AI Agents for Beginners, which fits a .NET path through the Agent Framework. (5) OWASP LLM and Agentic Top 10s, for security. (6) The Thoughtworks Radar every six months, to stay current.
- Other well-known free resources that I did not verify this session: DeepLearning.AI short courses (deeplearning.ai/short-courses), the Hugging Face Agents Course and MCP Course (huggingface.co/learn), OpenAI Academy and Cookbook, and Microsoft Learn's AI skills paths. Their existence comes from training knowledge, and their December 2026 status was not checked.

### Gaps
- The Hugging Face, DeepLearning.AI and OpenAI course catalogs were not verified for December 2026.
- I did not confirm whether Microsoft's courses include an Arabic translation.
