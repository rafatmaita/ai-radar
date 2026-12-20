using System.Net.Http.Json;
using System.Text.Json;
using AiRadar.UI.Models;

namespace AiRadar.UI.Services;

/// <summary>
/// Loads the research content JSON shipped as static assets of this Razor Class Library.
/// Each file is fetched once per service instance and cached.
/// </summary>
public sealed class ContentService(HttpClient http)
{
    public const string BasePath = "_content/AiRadar.UI/data/";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly Dictionary<string, object> _cache = new();

    public Task<ContentMeta> GetMetaAsync() => LoadAsync<ContentMeta>("meta.json");
    public async Task<IReadOnlyList<Trend>> GetTrendsAsync() => await LoadAsync<List<Trend>>("trends.json");
    public async Task<IReadOnlyList<SkillTrack>> GetSkillTracksAsync() => await LoadAsync<List<SkillTrack>>("skills.json");
    public async Task<IReadOnlyList<Workflow>> GetWorkflowsAsync() => await LoadAsync<List<Workflow>>("workflows.json");
    public async Task<IReadOnlyList<StackMapping>> GetStackMapAsync() => await LoadAsync<List<StackMapping>>("stackmap.json");

    private async Task<T> LoadAsync<T>(string file) where T : class
    {
        if (_cache.TryGetValue(file, out var cached)) return (T)cached;

        var value = await http.GetFromJsonAsync<T>(BasePath + file, Json)
                    ?? throw new InvalidOperationException($"Content file '{file}' is empty.");
        _cache[file] = value;
        return value;
    }
}
