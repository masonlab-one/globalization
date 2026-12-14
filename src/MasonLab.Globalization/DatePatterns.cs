using System.Globalization;
using System.Text.RegularExpressions;

namespace MasonLab.Globalization;

/// <summary>Date patterns derived from a culture.</summary>
public static partial class DatePatterns
{
    /// <summary>
    /// The culture's long date without its weekday, the way history and audit text names a day: "MMMM d, yyyy" in
    /// <c>en-US</c>, "d MMMM yyyy" in <c>en-GB</c>, "d MMMM، yyyy" in <c>ur-PK</c>.
    /// </summary>
    /// <param name="culture">The culture.</param>
    /// <returns>A custom format pattern for <see cref="DateTime.ToString(string, IFormatProvider)"/>.</returns>
    public static string LongDateWithoutWeekday(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        var pattern = WeekdayPart().Replace(culture.DateTimeFormat.LongDatePattern, string.Empty).Trim();
        return pattern.Length == 0 ? culture.DateTimeFormat.LongDatePattern : pattern;
    }

    // The weekday and the separators that tie it to the rest of the pattern, at its start, end or middle. The Arabic
    // comma (U+060C) separates in Urdu, Arabic and Persian patterns.
    [GeneratedRegex(@"^dddd[\s,،.]*|[\s,،]*dddd$|dddd[\s,،]*", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex WeekdayPart();
}
