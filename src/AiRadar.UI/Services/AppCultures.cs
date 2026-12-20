using System.Globalization;

namespace AiRadar.UI.Services;

/// <summary>The app's two languages and the rules for choosing between them.</summary>
public static class AppCultures
{
    public const string Default = "ar";
    public const string StorageKey = "BlazorCulture";

    public static IReadOnlyList<string> Supported { get; } = ["ar", "en"];

    /// <summary>Maps whatever is stored in the browser to a supported neutral culture; anything unknown → Arabic.</summary>
    public static string Resolve(string? stored)
    {
        if (string.IsNullOrWhiteSpace(stored)) return Default;
        var neutral = stored.Split('-')[0].ToLowerInvariant();
        return Supported.Contains(neutral) ? neutral : Default;
    }

    public static bool IsRtl(string lang) => lang == "ar";

    /// <summary>The language the app is currently running in ("ar" or "en").</summary>
    public static string Current => Resolve(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);

    /// <summary>
    /// Formats an ISO date (yyyy-MM-dd) as "20 December 2026" in the current culture,
    /// always in the Gregorian calendar (some Arabic cultures default to Hijri). Invalid input is returned unchanged.
    /// </summary>
    public static string FormatDate(string? iso)
    {
        if (!DateOnly.TryParseExact(iso, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return iso ?? "";

        var culture = (CultureInfo)CultureInfo.CurrentCulture.Clone();
        if (culture.DateTimeFormat.Calendar is not GregorianCalendar)
        {
            var gregorian = culture.OptionalCalendars.OfType<GregorianCalendar>().FirstOrDefault();
            if (gregorian is not null) culture.DateTimeFormat.Calendar = gregorian;
        }
        return date.ToString("d MMMM yyyy", culture);
    }
}
