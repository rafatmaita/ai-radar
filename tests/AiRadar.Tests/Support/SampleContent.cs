namespace AiRadar.Tests.Support;

public static class SampleContent
{
    public const string Meta = """
    { "lastUpdated": "2026-12-20", "headline": { "en": "Agents went mainstream.", "ar": "أصبحت الوكلاء سائدة." } }
    """;

    public const string Trends = """
    [
      { "id": "agents-mainstream", "category": "agents", "horizon": "now",
        "title": { "en": "Agents go mainstream", "ar": "الوكلاء تصبح سائدة" },
        "summary": { "en": "Summary", "ar": "ملخص" },
        "whyItMatters": { "en": "Why", "ar": "لماذا" },
        "sources": [{ "title": "Octoverse 2026", "url": "https://github.blog/octoverse", "date": "2026-10-28" }] },
      { "id": "eu-ai-act", "category": "society", "horizon": "watch",
        "title": { "en": "EU AI Act delays", "ar": "تأجيلات قانون الذكاء الاصطناعي الأوروبي" },
        "summary": { "en": "Summary", "ar": "ملخص" },
        "whyItMatters": { "en": "Why", "ar": "لماذا" },
        "sources": [{ "title": "AI Act timeline", "url": "https://artificialintelligenceact.eu/", "date": null }] }
    ]
    """;

    public const string Skills = """
    [
      { "id": "mern", "title": { "en": "MERN + AI", "ar": "MERN مع الذكاء الاصطناعي" },
        "description": { "en": "d", "ar": "و" },
        "levels": [
          { "level": "beginner", "skills": [
            { "id": "mern-ai-sdk", "title": { "en": "AI SDK basics", "ar": "أساسيات AI SDK" }, "description": { "en": "d", "ar": "و" }, "resources": [] },
            { "id": "mern-vector", "title": { "en": "Vector search", "ar": "البحث المتجهي" }, "description": { "en": "d", "ar": "و" }, "resources": [] } ] } ] },
      { "id": "dotnet", "title": { "en": ".NET + AI", "ar": ".NET مع الذكاء الاصطناعي" },
        "description": { "en": "d", "ar": "و" },
        "levels": [
          { "level": "beginner", "skills": [
            { "id": "dotnet-mea", "title": { "en": "Microsoft.Extensions.AI", "ar": "Microsoft.Extensions.AI" }, "description": { "en": "d", "ar": "و" }, "resources": [] } ] } ] }
    ]
    """;

    public const string Workflows = """
    [ { "id": "spec-first", "title": { "en": "Spec first", "ar": "المواصفات أولًا" },
        "before": { "en": "Code first", "ar": "الكود أولًا" }, "now": { "en": "Spec, then agent", "ar": "مواصفات ثم وكيل" },
        "tip": { "en": "Write AGENTS.md", "ar": "اكتب AGENTS.md" },
        "sources": [{ "title": "Fowler", "url": "https://martinfowler.com/", "date": "2026-01-01" }] } ]
    """;

    public const string StackMap = """
    [ { "id": "routing", "concept": { "en": "HTTP API", "ar": "واجهة HTTP" }, "mern": "Express router",
        "dotNet": "Minimal APIs (app.MapGet)", "note": { "en": "n", "ar": "م" } } ]
    """;

    public static Dictionary<string, string> All() => new()
    {
        ["meta.json"] = Meta, ["trends.json"] = Trends, ["skills.json"] = Skills,
        ["workflows.json"] = Workflows, ["stackmap.json"] = StackMap
    };
}
