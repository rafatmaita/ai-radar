using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace AiRadar.Tests;

/// <summary>Guards the one stylesheet that must serve both RTL (Arabic) and LTR (English).</summary>
public class StylesheetTests
{
    private static string Css([CallerFilePath] string here = "") =>
        File.ReadAllText(Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "../../src/AiRadar.UI/wwwroot/css/app.css")));

    // Regression: `unicode-bidi: plaintext` made Arabic paragraphs that start with a Latin
    // word ("Agent Framework هو …") flip to left-to-right with scrambled word order.
    [Fact]
    public void DoesNotUsePlaintextBidi() =>
        Assert.DoesNotMatch(new Regex(@"unicode-bidi:\s*plaintext"), Css());

    [Fact]
    public void UsesLogicalPropertiesOnly() =>
        Assert.DoesNotMatch(new Regex(@"(margin|padding|border)-(left|right)|(?<![-\w])(left|right)\s*:|text-align:\s*(left|right)"), Css());
}
