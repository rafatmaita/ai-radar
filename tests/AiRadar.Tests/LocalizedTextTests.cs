using AiRadar.UI.Models;

namespace AiRadar.Tests;

public class LocalizedTextTests
{
    private static readonly LocalizedText Text = new("Agents", "الوكلاء");

    [Fact]
    public void Get_ReturnsArabic_WhenLangAr() => Assert.Equal("الوكلاء", Text.Get("ar"));

    [Fact]
    public void Get_ReturnsEnglish_WhenLangEn() => Assert.Equal("Agents", Text.Get("en"));

    [Fact]
    public void Get_FallsBackToEnglish_WhenArabicEmpty() =>
        Assert.Equal("Agents", new LocalizedText("Agents", " ").Get("ar"));

    [Fact]
    public void Get_ReturnsEnglish_ForUnknownLang() => Assert.Equal("Agents", Text.Get("fr"));

    // In right-to-left text a leading "." or trailing "#" is direction-neutral and jumps to the
    // wrong side (".NET" renders as "NET."). Arabic output wraps these tokens in a
    // left-to-right isolate (U+2066 … U+2069).
    [Theory]
    [InlineData("تعلّم .NET الآن", "تعلّم \u2066.NET\u2069 الآن")]
    [InlineData("لغة C# حديثة", "لغة \u2066C#\u2069 حديثة")]
    [InlineData("مع ASP.NET Core", "مع ASP.NET Core")]
    [InlineData("الوكلاء", "الوكلاء")]
    public void Get_Arabic_IsolatesDirectionFragileTokens(string ar, string expected) =>
        Assert.Equal(expected, new LocalizedText("en", ar).Get("ar"));

    [Fact]
    public void Get_English_IsNeverRewritten() =>
        Assert.Equal("Learn .NET and C#", new LocalizedText("Learn .NET and C#", "x").Get("en"));
}
