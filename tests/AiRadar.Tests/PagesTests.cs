using AiRadar.Tests.Support;
using AiRadar.UI.Pages;
using Bunit;

namespace AiRadar.Tests;

public class PagesTests : AppTestContext
{
    public PagesTests() : base(SampleContent.All()) { }

    [Fact]
    public void Trends_RendersOneCardPerTrend_WithSafeExternalLinks()
    {
        using var _ = new CultureScope("ar");

        var cut = Render<Trends>();

        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("article.card").Count));
        Assert.Contains("الوكلاء تصبح سائدة", cut.Markup);
        Assert.All(cut.FindAll(".sources a"), a =>
        {
            Assert.Equal("_blank", a.GetAttribute("target"));
            Assert.Contains("noopener", a.GetAttribute("rel"));
        });
    }

    [Fact]
    public void Trends_CardIdMatchesTrendId_ForRadarDeepLinks()
    {
        var cut = Render<Trends>();

        cut.WaitForAssertion(() => Assert.NotNull(cut.Find("article#agents-mainstream")));
    }

    [Fact]
    public void Skills_TickingSkill_UpdatesTrackProgress()
    {
        using var _ = new CultureScope("en");
        var cut = Render<Skills>();
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("input[type=checkbox]").Count));

        cut.Find("input#skill-mern-ai-sdk").Change(true);

        cut.WaitForAssertion(() => Assert.Equal("50%", cut.Find(".progress-row .pct").TextContent.Trim()));
        Assert.Contains("done", cut.Find("li.skill").ClassList);
    }

    [Fact]
    public void Skills_SwitchingTrack_ShowsThatTracksSkills()
    {
        using var _ = new CultureScope("en");
        var cut = Render<Skills>();
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll(".tabs button").Count));

        cut.FindAll(".tabs button")[1].Click();

        cut.WaitForAssertion(() => Assert.NotNull(cut.Find("input#skill-dotnet-mea")));
        Assert.Equal("true", cut.FindAll(".tabs button")[1].GetAttribute("aria-pressed"));
        Assert.Equal("false", cut.FindAll(".tabs button")[0].GetAttribute("aria-pressed"));
        Assert.Empty(cut.FindAll("[role=tab], [role=tablist], [role=tabpanel]"));
    }

    [Fact]
    public void Home_ShowsLastUpdated_AndOneBlipPerTrend()
    {
        using var _ = new CultureScope("en");

        var cut = Render<Home>();

        cut.WaitForAssertion(() => Assert.Contains("2026", cut.Find("time").TextContent));
        Assert.Equal("2026-12-20", cut.Find("time").GetAttribute("datetime"));
        Assert.Equal(2, cut.FindAll("svg.radar a").Count);
        Assert.Equal("trends#agents-mainstream", cut.FindAll("svg.radar a")[0].GetAttribute("href"));
    }

    [Fact]
    public void Workflows_ShowsBeforeAndNow()
    {
        using var _ = new CultureScope("en");

        var cut = Render<Workflows>();

        cut.WaitForAssertion(() => Assert.Contains("Spec, then agent", cut.Find(".flow-col.now").TextContent));
        Assert.Contains("Code first", cut.Find(".flow-col.before").TextContent);
    }

    [Fact]
    public void StackMap_ShowsCodeNamesUntranslated()
    {
        using var _ = new CultureScope("ar");

        var cut = Render<StackMap>();

        cut.WaitForAssertion(() => Assert.Equal("Minimal APIs (app.MapGet)", cut.FindAll("tbody td.code")[1].TextContent.Trim()));
        Assert.Contains("واجهة HTTP", cut.Find("tbody").TextContent);
    }
}

public class PagesLoadErrorTests : AppTestContext
{
    public PagesLoadErrorTests() : base(new()) { } // every request → 404

    [Fact]
    public void Trends_ShowsLocalizedError_WhenFetchFails()
    {
        using var _ = new CultureScope("en");

        var cut = Render<Trends>();

        cut.WaitForAssertion(() => Assert.Contains("Couldn't load this content", cut.Find("[role=alert]").TextContent));
    }

    [Fact]
    public void Home_ShowsError_WhenFetchFails()
    {
        var cut = Render<Home>();

        cut.WaitForAssertion(() => Assert.NotNull(cut.Find("[role=alert]")));
    }
}
