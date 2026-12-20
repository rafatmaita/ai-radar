using System.Globalization;
using System.Text.Json;
using AiRadar.Tests.Support;
using AiRadar.UI.Components;
using AiRadar.UI.Models;
using Bunit;

namespace AiRadar.Tests;

public class RadarComponentTests : AppTestContext
{
    private static List<Trend> Trends() =>
        JsonSerializer.Deserialize<List<Trend>>(SampleContent.Trends, new JsonSerializerOptions(JsonSerializerDefaults.Web))!;

    // Regression: under the "ar" culture doubles format as "214٫85" (Arabic decimal separator),
    // which SVG cannot parse, so every blip disappeared.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BlipCoordinates_AreCultureInvariant(bool arabic)
    {
        using var scope = new CultureScope(arabic ? CultureScope.BrowserArabic() : new CultureInfo("en"));

        var cut = Render<Radar>(p => p.Add(r => r.Trends, Trends()));

        var circles = cut.FindAll("circle.blip");
        Assert.Equal(2, circles.Count);
        Assert.All(circles, c =>
        {
            foreach (var attr in new[] { "cx", "cy" })
                Assert.True(double.TryParse(c.GetAttribute(attr), NumberStyles.Float, CultureInfo.InvariantCulture, out _),
                    $"{attr}='{c.GetAttribute(attr)}' is not an invariant number");
        });
    }
}
