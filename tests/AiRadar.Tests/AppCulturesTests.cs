using AiRadar.Tests.Support;
using AiRadar.UI.Services;

namespace AiRadar.Tests;

public class AppCulturesTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("fr")]
    [InlineData("garbage!!")]
    public void Resolve_UnsupportedOrMissing_FallsBackToArabic(string? stored) =>
        Assert.Equal("ar", AppCultures.Resolve(stored));

    [Theory]
    [InlineData("en", "en")]
    [InlineData("EN", "en")]
    [InlineData("ar", "ar")]
    [InlineData("en-US", "en")]
    public void Resolve_SupportedCulture_ReturnsNeutralName(string stored, string expected) =>
        Assert.Equal(expected, AppCultures.Resolve(stored));

    [Fact]
    public void IsRtl_TrueOnlyForArabic()
    {
        Assert.True(AppCultures.IsRtl("ar"));
        Assert.False(AppCultures.IsRtl("en"));
    }

    [Fact]
    public void FormatDate_English_DayMonthYear()
    {
        using var _ = new CultureScope("en");
        Assert.Equal("20 December 2026", AppCultures.FormatDate("2026-12-20"));
    }

    [Fact]
    public void FormatDate_Arabic_UsesGregorianYear()
    {
        using var _ = new CultureScope("ar");
        var text = AppCultures.FormatDate("2026-12-20");
        Assert.True(text.Contains("2026") || text.Contains("٢٠٢٦"), text);
    }

    [Fact]
    public void FormatDate_InvalidInput_ReturnedAsIs() => Assert.Equal("soon", AppCultures.FormatDate("soon"));
}
