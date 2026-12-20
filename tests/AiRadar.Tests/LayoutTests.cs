using Bunit;
using AiRadar.Tests.Support;
using AiRadar.UI.Layout;

namespace AiRadar.Tests;

public class LayoutTests : AppTestContext
{
    [Fact]
    public void InArabic_NavUsesArabicLabels()
    {
        using var _ = new CultureScope("ar");

        var cut = Render<MainLayout>();

        var links = cut.FindAll("nav a").Select(a => a.TextContent.Trim()).ToList();
        Assert.Contains("الاتجاهات", links);
        Assert.Contains("المهارات", links);
        Assert.Equal(5, links.Count);
    }

    [Fact]
    public void InEnglish_NavUsesEnglishLabels()
    {
        using var _ = new CultureScope("en");

        var cut = Render<MainLayout>();

        Assert.Contains("Trends", cut.FindAll("nav a").Select(a => a.TextContent.Trim()));
    }

    // Regression: with <base href="/">, href="#main" resolves to "/#main" and jumped to Home.
    [Fact]
    public void SkipToContent_FocusesMain_WithoutNavigating()
    {
        var cut = Render<MainLayout>();

        Assert.Empty(cut.FindAll("a.skip-link"));
        cut.Find("button.skip-link").Click();

        JSInterop.VerifyFocusAsyncInvoke();
        Assert.NotNull(cut.Find("main#main[tabindex='-1']"));
    }
}
