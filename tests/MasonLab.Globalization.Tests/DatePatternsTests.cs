using System.Globalization;

namespace MasonLab.Globalization.Tests;

/// <summary>The long date without its weekday, in left-to-right and right-to-left cultures.</summary>
public sealed class DatePatternsTests
{
    private static readonly DateTime Day = new(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData("en-US", "October 15, 2026")]
    [InlineData("en-GB", "15 October 2026")]
    [InlineData("de-DE", "15. Oktober 2026")]
    public void The_weekday_and_its_separator_are_removed(string name, string expected)
    {
        var culture = CultureInfo.GetCultureInfo(name);

        Assert.Equal(expected, Day.ToString(DatePatterns.LongDateWithoutWeekday(culture), culture));
    }

    [Theory]
    [InlineData("ur-PK")]
    [InlineData("ar-SA")]
    [InlineData("fa-IR")]
    [InlineData("en-PK")]
    [InlineData("ja-JP")]
    public void No_culture_keeps_a_weekday(string name)
    {
        var culture = CultureInfo.GetCultureInfo(name);
        var pattern = DatePatterns.LongDateWithoutWeekday(culture);

        Assert.DoesNotContain("dddd", pattern, StringComparison.Ordinal);
        Assert.DoesNotContain(culture.DateTimeFormat.GetDayName(Day.DayOfWeek), Day.ToString(pattern, culture), StringComparison.Ordinal);
        Assert.False(string.IsNullOrWhiteSpace(pattern.Trim(',', '،', ' ')));
    }

    [Fact]
    public void The_urdu_long_date_reads_day_month_year()
    {
        var culture = CultureInfo.GetCultureInfo("ur-PK");

        var text = Day.ToString(DatePatterns.LongDateWithoutWeekday(culture), culture);

        Assert.StartsWith("15", text, StringComparison.Ordinal);
        Assert.EndsWith("2026", text, StringComparison.Ordinal);
        Assert.Contains(culture.DateTimeFormat.GetMonthName(10), text, StringComparison.Ordinal);
    }
}
