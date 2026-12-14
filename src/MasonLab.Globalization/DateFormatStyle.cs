namespace MasonLab.Globalization;

/// <summary>
/// How a short date (the <c>"d"</c> format) reads in a composed culture. The fixed styles keep their own separators
/// whatever the culture; month names still come from the culture.
/// </summary>
public enum DateFormatStyle
{
    /// <summary>The culture's own short date. The default.</summary>
    Culture = 0,

    /// <summary>2026-10-15.</summary>
    Iso = 1,

    /// <summary>15/10/2026.</summary>
    DayMonthYear = 2,

    /// <summary>10/15/2026.</summary>
    MonthDayYear = 3,

    /// <summary>15 Oct 2026, with the culture's month abbreviation.</summary>
    DayMonthNameYear = 4,
}
