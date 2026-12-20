using AiRadar.Tests.Support;
using AiRadar.UI.Components;
using Bunit;
using Bunit.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace AiRadar.Tests;

public class LanguageToggleTests : BunitContext
{
    [Fact]
    public void InArabic_OffersEnglish_AndClickStoresEnAndForceReloads()
    {
        using var _ = new CultureScope("ar");
        JSInterop.SetupVoid("blazorCulture.set", "en").SetVoidResult();

        var cut = Render<LanguageToggle>();
        var button = cut.Find("button");
        Assert.Equal("English", button.TextContent.Trim());

        button.Click();

        Assert.Equal("en", JSInterop.VerifyInvoke("blazorCulture.set").Arguments.Single());
        var nav = Services.GetRequiredService<BunitNavigationManager>();
        Assert.True(nav.History.First().Options.ForceLoad);
    }

    [Fact]
    public void InEnglish_OffersArabic()
    {
        using var _ = new CultureScope("en");

        var cut = Render<LanguageToggle>();

        Assert.Equal("العربية", cut.Find("button").TextContent.Trim());
    }
}
