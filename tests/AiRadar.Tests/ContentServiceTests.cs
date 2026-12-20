using AiRadar.Tests.Support;
using AiRadar.UI.Services;

namespace AiRadar.Tests;

public class ContentServiceTests
{
    private const string TrendsJson = """
    [{ "id": "agents", "category": "agents",
       "title": { "en": "Agents", "ar": "الوكلاء" },
       "summary": { "en": "s", "ar": "م" },
       "whyItMatters": { "en": "w", "ar": "ل" },
       "sources": [{ "title": "GitHub Octoverse", "url": "https://github.blog/", "date": "2026-10-28" }] }]
    """;

    [Fact]
    public async Task GetTrends_DeserializesJson()
    {
        var handler = new FakeHandler(new() { ["trends.json"] = TrendsJson });
        var sut = new ContentService(FakeHandler.Client(handler));

        var trends = await sut.GetTrendsAsync();

        var trend = Assert.Single(trends);
        Assert.Equal("الوكلاء", trend.Title.Get("ar"));
        Assert.Equal("2026-10-28", trend.Sources[0].Date);
    }

    [Fact]
    public async Task GetTrends_RequestsCorrectPath()
    {
        var handler = new FakeHandler(new() { ["trends.json"] = TrendsJson });
        var sut = new ContentService(FakeHandler.Client(handler));

        await sut.GetTrendsAsync();

        Assert.EndsWith("_content/AiRadar.UI/data/trends.json", handler.Requests.Single().AbsolutePath);
    }

    [Fact]
    public async Task GetTrends_CachesAfterFirstLoad()
    {
        var handler = new FakeHandler(new() { ["trends.json"] = TrendsJson });
        var sut = new ContentService(FakeHandler.Client(handler));

        await sut.GetTrendsAsync();
        await sut.GetTrendsAsync();

        Assert.Single(handler.Requests);
    }
}
