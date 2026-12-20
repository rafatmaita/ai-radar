using AiRadar.UI.Models;

namespace AiRadar.UI.Services;

public sealed record RadarBlip(Trend Trend, double X, double Y, string Category, string Horizon);

/// <summary>
/// Places trends on a 400×400 SVG radar: the quadrant comes from the category,
/// the ring from the horizon (now = inner, watch = outer).
/// </summary>
public static class RadarLayout
{
    public const double Center = 200;
    public const double RingWidth = 60;

    /// <summary>Counter-clockwise from 3 o'clock: models, agents, devtools, society.</summary>
    public static IReadOnlyList<string> Categories { get; } = ["models", "agents", "devtools", "society"];
    public static IReadOnlyList<string> Horizons { get; } = ["now", "next", "watch"];

    // Three radii per ring, cycled, so neighbours in a crowded cell never sit on the same arc.
    private static readonly double[] RadiusSteps = [0.35, 0.62, 0.88];
    private const double AnglePadding = 8, AngleSpan = 74;

    public static IReadOnlyList<RadarBlip> Place(IReadOnlyList<Trend> trends)
    {
        var normalized = trends.Select(t => (
            Trend: t,
            Category: Categories.Contains(t.Category) ? t.Category : "society",
            Horizon: Horizons.Contains(t.Horizon) ? t.Horizon : "watch"));

        var blips = new List<RadarBlip>();
        foreach (var cell in normalized.GroupBy(n => (n.Category, n.Horizon)))
        {
            var items = cell.ToList();
            var quadrantStart = Categories.IndexOf(cell.Key.Category) * 90.0;
            var ringInner = Horizons.IndexOf(cell.Key.Horizon) * RingWidth;
            var step = AngleSpan / items.Count;

            for (var i = 0; i < items.Count; i++)
            {
                var deg = quadrantStart + AnglePadding + (i + 0.5) * step;
                var r = ringInner + RingWidth * RadiusSteps[i % RadiusSteps.Length];
                var rad = deg * Math.PI / 180;
                blips.Add(new RadarBlip(items[i].Trend,
                    Math.Round(Center + r * Math.Cos(rad), 2),
                    Math.Round(Center - r * Math.Sin(rad), 2), // SVG y grows downward
                    cell.Key.Category, cell.Key.Horizon));
            }
        }
        return blips;
    }

    private static int IndexOf(this IReadOnlyList<string> list, string value) => list.ToList().IndexOf(value);
}
