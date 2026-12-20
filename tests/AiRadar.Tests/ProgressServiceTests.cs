using AiRadar.UI.Services;
using Bunit;

namespace AiRadar.Tests;

public class ProgressServiceTests
{
    private readonly BunitJSInterop _js = new();

    private async Task<ProgressService> CreateAsync(string? stored)
    {
        _js.Setup<string?>("localStorage.getItem", "airadar.progress").SetResult(stored);
        _js.SetupVoid("localStorage.setItem", _ => true).SetVoidResult();
        var sut = new ProgressService(_js.JSRuntime);
        await sut.InitializeAsync();
        return sut;
    }

    [Fact]
    public async Task Toggle_PersistsJsonArray()
    {
        var sut = await CreateAsync(null);

        await sut.ToggleAsync("rag-basics");

        Assert.True(sut.IsDone("rag-basics"));
        var call = _js.VerifyInvoke("localStorage.setItem");
        Assert.Equal("airadar.progress", call.Arguments[0]);
        Assert.Equal("[\"rag-basics\"]", call.Arguments[1]);
    }

    [Fact]
    public async Task Toggle_Twice_Unmarks()
    {
        var sut = await CreateAsync(null);

        await sut.ToggleAsync("a");
        await sut.ToggleAsync("a");

        Assert.False(sut.IsDone("a"));
    }

    [Fact]
    public async Task Initialize_RestoresStoredIds()
    {
        var sut = await CreateAsync("[\"a\",\"b\"]");

        Assert.True(sut.IsDone("a"));
        Assert.True(sut.IsDone("b"));
    }

    [Theory]
    [InlineData("{not json")]
    [InlineData("42")]
    [InlineData("[1,2]")]
    public async Task Initialize_CorruptJson_StartsEmpty(string stored)
    {
        var sut = await CreateAsync(stored);

        Assert.False(sut.IsDone("a"));
        Assert.Equal(0, sut.PercentComplete(["a"]));
    }

    [Fact]
    public async Task Percent_IgnoresUnknownStoredIds()
    {
        var sut = await CreateAsync("[\"a\",\"gone\"]");

        Assert.Equal(50, sut.PercentComplete(["a", "b"]));
    }

    [Fact]
    public async Task Percent_RoundsDown()
    {
        var sut = await CreateAsync("[\"a\"]");

        Assert.Equal(33, sut.PercentComplete(["a", "b", "c"]));
    }

    [Fact]
    public async Task Percent_EmptyList_IsZero()
    {
        var sut = await CreateAsync("[\"a\"]");

        Assert.Equal(0, sut.PercentComplete([]));
    }

    [Fact]
    public async Task Toggle_RaisesChanged()
    {
        var sut = await CreateAsync(null);
        var raised = 0;
        sut.Changed += () => raised++;

        await sut.ToggleAsync("a");

        Assert.Equal(1, raised);
    }
}
