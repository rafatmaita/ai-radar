using System.Text.Json;
using AiRadar.Tests.Support;
using AiRadar.UI.Models;
using AiRadar.UI.Services;

namespace AiRadar.Tests;

public class RadarLayoutTests
{
    private static Trend Make(string id, string category, string horizon) =>
        new(id, category, new("t", "t"), new("s", "s"), new("w", "w"), [], horizon);

    private static (double r, double deg) Polar(RadarBlip b)
    {
        double dx = b.X - RadarLayout.Center, dy = RadarLayout.Center - b.Y; // y grows downward in SVG
        var deg = Math.Atan2(dy, dx) * 180 / Math.PI;
        return (Math.Sqrt(dx * dx + dy * dy), (deg + 360) % 360);
    }

    [Theory]
    [InlineData("now", 0, 60)]
    [InlineData("next", 60, 120)]
    [InlineData("watch", 120, 180)]
    public void Blip_SitsInsideItsHorizonRing(string horizon, double min, double max)
    {
        var blips = RadarLayout.Place([Make("a", "models", horizon), Make("b", "models", horizon), Make("c", "models", horizon)]);

        Assert.All(blips, b => Assert.InRange(Polar(b).r, min, max));
    }

    [Theory]
    [InlineData("models", 0)]
    [InlineData("agents", 90)]
    [InlineData("devtools", 180)]
    [InlineData("society", 270)]
    public void Blip_SitsInsideItsCategoryQuadrant(string category, double startDeg)
    {
        var blips = RadarLayout.Place([Make("a", category, "next"), Make("b", category, "next")]);

        Assert.All(blips, b => Assert.InRange(Polar(b).deg, startDeg, startDeg + 90));
    }

    [Fact]
    public void BlipsInSameCell_DoNotOverlap()
    {
        var blips = RadarLayout.Place(Enumerable.Range(0, 4).Select(i => Make($"t{i}", "agents", "now")).ToList());

        foreach (var a in blips)
        foreach (var b in blips.Where(x => x != a))
            Assert.True(Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2)) >= 14, $"{a.Trend.Id} overlaps {b.Trend.Id}");
    }

    [Fact]
    public void UnknownCategoryAndHorizon_StillPlacedOnRadar()
    {
        var blip = Assert.Single(RadarLayout.Place([Make("x", "weird", "someday")]));

        Assert.InRange(Polar(blip).r, 120, 180);
        Assert.Equal("society", blip.Category);
    }

    [Fact]
    public void TrendJson_ReadsHorizon()
    {
        var trends = JsonSerializer.Deserialize<List<Trend>>(SampleContent.Trends, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

        Assert.Equal("now", trends[0].Horizon);
    }
}
