namespace AiRadar.UI.Models;

public sealed record Source(string Title, string Url, string? Date);

/// <summary>
/// Category is the radar quadrant: models | agents | devtools | society.
/// Horizon is the radar ring — when it affects your work: now | next | watch.
/// </summary>
public sealed record Trend(
    string Id, string Category, LocalizedText Title, LocalizedText Summary,
    LocalizedText WhyItMatters, List<Source> Sources, string Horizon);

public sealed record Skill(string Id, LocalizedText Title, LocalizedText Description, List<Source> Resources);

/// <summary>Level is one of: beginner, intermediate, advanced.</summary>
public sealed record SkillLevel(string Level, List<Skill> Skills);

/// <summary>Id is one of: general, mern, dotnet.</summary>
public sealed record SkillTrack(string Id, LocalizedText Title, LocalizedText Description, List<SkillLevel> Levels);

public sealed record Workflow(
    string Id, LocalizedText Title, LocalizedText Before, LocalizedText Now,
    LocalizedText Tip, List<Source> Sources);

/// <summary>Mern / DotNet are code names and stay untranslated.</summary>
public sealed record StackMapping(string Id, LocalizedText Concept, string Mern, string DotNet, LocalizedText Note);

public sealed record ContentMeta(string LastUpdated, LocalizedText Headline);
