using System.Collections;
using System.Globalization;
using System.Resources;
using AiRadar.UI.Resources;

namespace AiRadar.Tests;

public class ResourceTests
{
    private static Dictionary<string, string> Load(CultureInfo culture)
    {
        var rm = new ResourceManager(typeof(SharedResource).FullName!, typeof(SharedResource).Assembly);
        var set = rm.GetResourceSet(culture, createIfNotExists: true, tryParents: false)
                  ?? throw new InvalidOperationException($"No resources for '{culture.Name}'.");
        return set.Cast<DictionaryEntry>().ToDictionary(e => (string)e.Key, e => (string)e.Value!);
    }

    [Fact]
    public void Resx_ArabicHasEveryEnglishKey_NonEmpty()
    {
        var en = Load(CultureInfo.InvariantCulture);
        var ar = Load(new CultureInfo("ar"));

        Assert.NotEmpty(en);
        Assert.Empty(en.Keys.Except(ar.Keys));
        Assert.All(ar, kv => Assert.False(string.IsNullOrWhiteSpace(kv.Value), kv.Key));
    }

    [Fact]
    public void Resx_HasAllKeysThePagesUse()
    {
        string[] required =
        [
            "AppName", "Tagline", "NavHome", "NavTrends", "NavSkills", "NavWorkflows", "NavStackMap",
            "LastUpdated", "Sources", "WhyItMatters", "Before", "Now", "Tip", "Progress",
            "Beginner", "Intermediate", "Advanced", "Loading", "LoadError", "SwitchLanguage",
            "Concept", "Note", "Resources", "TrendsIntro", "SkillsIntro", "WorkflowsIntro", "StackMapIntro",
            "OverallProgress", "TopTrends", "SeeAll", "NotFound"
        ];
        var en = Load(CultureInfo.InvariantCulture);

        Assert.Empty(required.Except(en.Keys));
    }
}
