using System.Runtime.CompilerServices;
using System.Text.Json;
using AiRadar.UI.Models;
using AiRadar.UI.Services;

namespace AiRadar.Tests;

/// <summary>Guards the real shipped content: fully bilingual, sourced, and well-formed.</summary>
public class ContentCompletenessTests
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private static string DataDir([CallerFilePath] string here = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "../../src/AiRadar.UI/wwwroot/data"));

    private static T Read<T>(string file) =>
        JsonSerializer.Deserialize<T>(File.ReadAllText(Path.Combine(DataDir(), file)), Json)
        ?? throw new InvalidOperationException(file + " is empty");

    private static void AssertBilingual(LocalizedText? text, string where)
    {
        Assert.True(text is not null, $"{where}: missing text");
        Assert.False(string.IsNullOrWhiteSpace(text!.En), $"{where}: missing English");
        Assert.False(string.IsNullOrWhiteSpace(text.Ar), $"{where}: missing Arabic");
        Assert.True(text.Ar.Any(c => c is >= '\u0600' and <= '\u06FF'), $"{where}: Arabic text has no Arabic letters");
        // "وBlazor": the Arabic conjunction glued to a Latin word breaks bidi ordering ("MAUIو Blazorو").
        var glued = System.Text.RegularExpressions.Regex.Match(text.Ar, @"(?<![\u0600-\u06FF])[وب](?=[A-Za-z.])");
        Assert.False(glued.Success, $"{where}: Arabic prefix glued to Latin text near '{(glued.Success ? text.Ar.Substring(Math.Max(0, glued.Index - 10), Math.Min(30, text.Ar.Length - Math.Max(0, glued.Index - 10))) : "")}' — add a space");
    }

    private static void AssertSources(IReadOnlyList<Source>? sources, string where, bool required = true)
    {
        Assert.True(sources is not null, $"{where}: sources missing");
        if (required) Assert.True(sources!.Count > 0, $"{where}: needs at least one source");
        foreach (var s in sources!)
        {
            Assert.False(string.IsNullOrWhiteSpace(s.Title), $"{where}: source without title");
            Assert.True(Uri.TryCreate(s.Url, UriKind.Absolute, out var u) && u.Scheme == "https", $"{where}: bad URL '{s.Url}'");
            if (s.Date is not null)
                Assert.True(DateOnly.TryParseExact(s.Date, "yyyy-MM-dd", out _) || System.Text.RegularExpressions.Regex.IsMatch(s.Date, @"^\d{4}(-\d{2})?$"),
                    $"{where}: bad date '{s.Date}'");
        }
    }

    [Fact]
    public void Meta_IsComplete()
    {
        var meta = Read<ContentMeta>("meta.json");
        Assert.True(DateOnly.TryParseExact(meta.LastUpdated, "yyyy-MM-dd", out _));
        AssertBilingual(meta.Headline, "meta.headline");
    }

    [Fact]
    public void Trends_AreBilingual_Sourced_AndOnTheRadar()
    {
        var trends = Read<List<Trend>>("trends.json");

        Assert.InRange(trends.Count, 8, 12);
        Assert.Equal(trends.Count, trends.Select(t => t.Id).Distinct().Count());
        foreach (var t in trends)
        {
            Assert.Contains(t.Category, RadarLayout.Categories);
            Assert.Contains(t.Horizon, RadarLayout.Horizons);
            AssertBilingual(t.Title, $"trend {t.Id}.title");
            AssertBilingual(t.Summary, $"trend {t.Id}.summary");
            AssertBilingual(t.WhyItMatters, $"trend {t.Id}.whyItMatters");
            AssertSources(t.Sources, $"trend {t.Id}");
        }
        Assert.Contains(trends, t => t.Horizon == "now");
    }

    [Fact]
    public void Skills_HaveThreeTracks_ThreeLevels_UniqueIds()
    {
        var tracks = Read<List<SkillTrack>>("skills.json");

        Assert.Equal(["general", "mern", "dotnet"], tracks.Select(t => t.Id));
        var allIds = new List<string>();
        foreach (var track in tracks)
        {
            AssertBilingual(track.Title, $"track {track.Id}.title");
            AssertBilingual(track.Description, $"track {track.Id}.description");
            Assert.Equal(["beginner", "intermediate", "advanced"], track.Levels.Select(l => l.Level));
            foreach (var level in track.Levels)
            {
                Assert.InRange(level.Skills.Count, 3, 5);
                foreach (var s in level.Skills)
                {
                    allIds.Add(s.Id);
                    AssertBilingual(s.Title, $"skill {s.Id}.title");
                    AssertBilingual(s.Description, $"skill {s.Id}.description");
                    AssertSources(s.Resources, $"skill {s.Id}", required: false);
                }
            }
        }
        Assert.Equal(allIds.Count, allIds.Distinct().Count());
    }

    [Fact]
    public void Workflows_AreBilingual_AndSourced()
    {
        var flows = Read<List<Workflow>>("workflows.json");

        Assert.InRange(flows.Count, 6, 10);
        foreach (var f in flows)
        {
            AssertBilingual(f.Title, $"workflow {f.Id}.title");
            AssertBilingual(f.Before, $"workflow {f.Id}.before");
            AssertBilingual(f.Now, $"workflow {f.Id}.now");
            AssertBilingual(f.Tip, $"workflow {f.Id}.tip");
            AssertSources(f.Sources, $"workflow {f.Id}");
        }
    }

    [Fact]
    public void StackMap_IsComplete()
    {
        var rows = Read<List<StackMapping>>("stackmap.json");

        Assert.InRange(rows.Count, 12, 18);
        Assert.Equal(rows.Count, rows.Select(r => r.Id).Distinct().Count());
        foreach (var r in rows)
        {
            AssertBilingual(r.Concept, $"map {r.Id}.concept");
            AssertBilingual(r.Note, $"map {r.Id}.note");
            Assert.False(string.IsNullOrWhiteSpace(r.Mern), $"map {r.Id}.mern");
            Assert.False(string.IsNullOrWhiteSpace(r.DotNet), $"map {r.Id}.dotNet");
        }
    }
}
