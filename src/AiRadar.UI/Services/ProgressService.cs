using System.Text.Json;
using Microsoft.JSInterop;

namespace AiRadar.UI.Services;

/// <summary>
/// Which skills the user has ticked off, persisted in the browser's localStorage
/// as a JSON array of skill ids. No account or server involved.
/// </summary>
public sealed class ProgressService(IJSRuntime js)
{
    public const string StorageKey = "airadar.progress";

    private HashSet<string> _done = new(StringComparer.Ordinal);
    private bool _initialized;

    public event Action? Changed;

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;

        var raw = await js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
        _done = Parse(raw);
    }

    public bool IsDone(string skillId) => _done.Contains(skillId);

    public async Task ToggleAsync(string skillId)
    {
        if (!_done.Add(skillId)) _done.Remove(skillId);
        await js.InvokeVoidAsync("localStorage.setItem", StorageKey, JsonSerializer.Serialize(_done.Order()));
        Changed?.Invoke();
    }

    /// <summary>
    /// Percentage (0–100, rounded down) of <paramref name="allSkillIds"/> that are done.
    /// Stored ids that no longer exist in the content are ignored.
    /// </summary>
    public int PercentComplete(IEnumerable<string> allSkillIds)
    {
        var all = allSkillIds.ToList();
        if (all.Count == 0) return 0;
        return all.Count(_done.Contains) * 100 / all.Count;
    }

    private static HashSet<string> Parse(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return new(StringComparer.Ordinal);
        try
        {
            var ids = JsonSerializer.Deserialize<string[]>(raw) ?? [];
            return new HashSet<string>(ids, StringComparer.Ordinal);
        }
        catch (JsonException)
        {
            // Corrupted or hand-edited storage: start fresh rather than crash the app.
            return new(StringComparer.Ordinal);
        }
    }
}
