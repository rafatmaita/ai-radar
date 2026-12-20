using System.Globalization;

namespace AiRadar.Tests.Support;

/// <summary>Temporarily switches the current (UI) culture of the test thread.</summary>
public sealed class CultureScope : IDisposable
{
    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;
    private readonly CultureInfo _ui = CultureInfo.CurrentUICulture;

    public CultureScope(string name) : this(new CultureInfo(name)) { }

    public CultureScope(CultureInfo culture)
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = culture;
    }

    /// <summary>
    /// Arabic as the browser's WebAssembly ICU formats it: "٫" decimal separator.
    /// (Desktop ICU data for neutral "ar" uses "." — so tests must force it.)
    /// </summary>
    public static CultureInfo BrowserArabic()
    {
        var c = (CultureInfo)new CultureInfo("ar").Clone();
        c.NumberFormat.NumberDecimalSeparator = "\u066B";
        return c;
    }

    public void Dispose()
    {
        CultureInfo.CurrentCulture = _culture;
        CultureInfo.CurrentUICulture = _ui;
    }
}
