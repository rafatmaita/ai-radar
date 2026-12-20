using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace AiRadar.UI.Models;

/// <summary>A piece of content text in both supported languages.</summary>
public sealed partial record LocalizedText(
    [property: JsonPropertyName("en")] string En,
    [property: JsonPropertyName("ar")] string Ar)
{
    private const string Lri = "\u2066", Pdi = "\u2069";

    /// <summary>Arabic for "ar" when present; English otherwise (the fallback for missing translations).</summary>
    public string Get(string lang) =>
        lang == "ar" && !string.IsNullOrWhiteSpace(Ar) ? IsolateFragileTokens(Ar) : En;

    /// <summary>
    /// Wraps tech names whose first/last character is direction-neutral (".NET", "C#", "F#", "C++")
    /// in a left-to-right isolate so they don't render as "NET." or "#C" inside Arabic text.
    /// </summary>
    public static string IsolateFragileTokens(string text) =>
        FragileToken().Replace(text, m => Lri + m.Value + Pdi);

    [GeneratedRegex(@"(?<![A-Za-z0-9])(\.NET|C#|F#|C\+\+)(?![A-Za-z0-9#+])")]
    private static partial Regex FragileToken();
}
