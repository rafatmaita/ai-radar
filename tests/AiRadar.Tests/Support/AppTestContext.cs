using AiRadar.UI.Services;
using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace AiRadar.Tests.Support;

/// <summary>bUnit context with the app's real services; content comes from <see cref="FakeHandler"/>.</summary>
public abstract class AppTestContext : BunitContext
{
    protected FakeHandler Http { get; }

    protected AppTestContext(Dictionary<string, string>? content = null)
    {
        Http = new FakeHandler(content ?? new());
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddLocalization();
        Services.AddSingleton(new ContentService(FakeHandler.Client(Http)));
        Services.AddScoped<ProgressService>();
    }
}
