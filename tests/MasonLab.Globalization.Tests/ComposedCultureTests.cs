using System.Globalization;

namespace MasonLab.Globalization.Tests;

/// <summary>
/// A composed culture formats with its culture's conventions, its currency's symbol or spaced code, the chosen date
/// style and digit grouping; read-only and built once per combination.
/// </summary>
public sealed class ComposedCultureTests
{
    private static readonly DateTime Morning = new(2026, 10, 15, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void A_currency_the_cultures_region_uses_keeps_its_native_symbol()
    {
        var pakistan = CultureInfo.GetCultureInfo("en-PK");

        var culture = ComposedCulture.Create("en-PK", "PKR");

        Assert.Equal(pakistan.NumberFormat.CurrencySymbol, culture.NumberFormat.CurrencySymbol);
        Assert.NotEqual("PKR", culture.NumberFormat.CurrencySymbol);
        // Two decimals (paisa) from ISO 4217, whatever digits this machine's culture data shows for PKR.
        Assert.Equal(2, culture.NumberFormat.CurrencyDecimalDigits);
        Assert.Equal(1234.5m.ToString("C2", pakistan), 1234.5m.ToString("C", culture));
        Assert.Equal((-1234.5m).ToString("C2", pakistan), (-1234.5m).ToString("C", culture));
        Assert.Equal("$1,234.50", 1234.5m.ToString("C", ComposedCulture.Create("en-US", "USD")));
    }

    [Fact]
    public void A_foreign_currency_replaces_the_regions_symbol_with_its_spaced_code()
    {
        var culture = ComposedCulture.Create("en-US", "PKR");

        Assert.Equal("PKR 1,234.50", 1234.5m.ToString("C", culture));
        Assert.Equal("-PKR 1,234.50", (-1234.5m).ToString("C", culture));
        Assert.Equal("EUR 1,234.50", 1234.5m.ToString("C", ComposedCulture.Create("en-US", "EUR")));
    }

    [Fact]
    public void A_foreign_code_takes_the_cultures_separators_and_placement()
    {
        var culture = ComposedCulture.Create("de-DE", "USD");

        Assert.Equal("USD", culture.NumberFormat.CurrencySymbol);
        Assert.Equal("1.234,50 USD", 1234.5m.ToString("C", culture));
        Assert.Equal("1.234,50", 1234.5m.ToString("N2", ComposedCulture.Create("de-DE", "EUR")));
    }

    [Fact]
    public void A_currency_without_minor_units_shows_none()
    {
        var culture = ComposedCulture.Create("en-US", "JPY");

        Assert.Equal(0, culture.NumberFormat.CurrencyDecimalDigits);
        Assert.Equal("JPY 1,234", 1234m.ToString("C", culture));
        Assert.Equal("KWD 1,234.500", 1234.5m.ToString("C", ComposedCulture.Create("en-US", "KWD")));
    }

    [Theory]
    [InlineData("en-US", "PKR", 2)]
    [InlineData("en-PK", "PKR", 2)]
    [InlineData("ar-IQ", "IQD", 3)]
    [InlineData("en-US", "IQD", 3)]
    [InlineData("ja-JP", "JPY", 0)]
    public void Amounts_show_the_iso_minor_units_on_every_machine(string name, string currency, int digits)
    {
        Assert.Equal(digits, ComposedCulture.Create(name, currency).NumberFormat.CurrencyDecimalDigits);
    }

    [Fact]
    public void Lakh_grouping_groups_in_twos_after_the_first_three_digits()
    {
        var culture = ComposedCulture.Create("en-PK", "PKR", grouping: DigitGrouping.Lakh);

        Assert.Equal("1,23,45,678.50", 12345678.5m.ToString("N2", culture));
        Assert.EndsWith("1,23,45,678.50", 12345678.5m.ToString("C", culture), StringComparison.Ordinal);
        Assert.Equal("1,23,45,678.50", 12345678.5m.ToString("N2", ComposedCulture.Create("ur-PK", "PKR", grouping: DigitGrouping.Lakh)));
        Assert.Equal("PKR 12,34,567.00", 1234567m.ToString("C", ComposedCulture.Create("en-US", "PKR", grouping: DigitGrouping.Lakh)));
    }

    [Fact]
    public void Thousands_grouping_overrides_a_lakh_culture()
    {
        Assert.Equal("12,34,567.00", 1234567m.ToString("N2", CultureInfo.GetCultureInfo("en-IN")));
        Assert.Equal("1,234,567.00", 1234567m.ToString("N2", ComposedCulture.Create("en-IN", "INR", grouping: DigitGrouping.Thousands)));
    }

    [Theory]
    [InlineData(DateFormatStyle.Iso, "2026-10-15")]
    [InlineData(DateFormatStyle.DayMonthYear, "15/10/2026")]
    [InlineData(DateFormatStyle.MonthDayYear, "10/15/2026")]
    [InlineData(DateFormatStyle.DayMonthNameYear, "15 Okt. 2026")]
    public void The_short_date_follows_the_chosen_style_with_fixed_separators(DateFormatStyle style, string expected)
    {
        // de-DE separates with dots: a chosen style keeps its own separators, and month names stay the culture's.
        Assert.Equal(expected, Morning.ToString("d", ComposedCulture.Create("de-DE", "EUR", style)));
    }

    [Fact]
    public void The_culture_style_keeps_the_cultures_short_date()
    {
        var pakistan = CultureInfo.GetCultureInfo("en-PK");

        var culture = ComposedCulture.Create("en-PK", "PKR", DateFormatStyle.Culture);

        Assert.Equal(pakistan.DateTimeFormat.ShortDatePattern, culture.DateTimeFormat.ShortDatePattern);
        Assert.Equal(Morning.ToString("d", pakistan), Morning.ToString("d", culture));
    }

    [Fact]
    public void Create_rejects_unknown_parts()
    {
        Assert.Throws<ArgumentException>(() => ComposedCulture.Create("xx-ZZ", "PKR"));
        Assert.Throws<ArgumentException>(() => ComposedCulture.Create("en-PK", "ABC"));
        Assert.Throws<ArgumentOutOfRangeException>(() => ComposedCulture.Create("en-PK", "PKR", (DateFormatStyle)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => ComposedCulture.Create("en-PK", "PKR", grouping: (DigitGrouping)99));
    }

    [Fact]
    public void TryCreate_reports_unknown_parts()
    {
        Assert.True(ComposedCulture.TryCreate("en-pk", "pkr", DateFormatStyle.Iso, DigitGrouping.Lakh, out var culture));
        Assert.Equal("en-PK", culture.Name);
        Assert.Equal("Rs", culture.NumberFormat.CurrencySymbol);

        Assert.False(ComposedCulture.TryCreate("xx-ZZ", "PKR", DateFormatStyle.Culture, DigitGrouping.Culture, out _));
        Assert.False(ComposedCulture.TryCreate("en-PK", "ABC", DateFormatStyle.Culture, DigitGrouping.Culture, out _));
        Assert.False(ComposedCulture.TryCreate(null, null, DateFormatStyle.Culture, DigitGrouping.Culture, out _));
    }

    [Fact]
    public void Stale_stored_values_fall_back_to_en_US_US_dollars_and_the_cultures_own_styles()
    {
        var culture = ComposedCulture.CreateOrDefault("xx-ZZ", "ABC", (DateFormatStyle)99, (DigitGrouping)99);

        Assert.Equal(ComposedCulture.DefaultCultureName, culture.Name);
        Assert.Equal("$", culture.NumberFormat.CurrencySymbol);
        Assert.Equal(CultureInfo.GetCultureInfo("en-US").DateTimeFormat.ShortDatePattern, culture.DateTimeFormat.ShortDatePattern);
        Assert.Same(culture, ComposedCulture.CreateOrDefault(null, null));
    }

    [Fact]
    public void The_culture_is_read_only_and_leaves_the_shared_culture_untouched()
    {
        var culture = ComposedCulture.Create("en-US", "PKR", DateFormatStyle.Iso, DigitGrouping.Lakh);

        Assert.True(culture.IsReadOnly);
        Assert.True(culture.NumberFormat.IsReadOnly);
        Assert.Equal("$", CultureInfo.GetCultureInfo("en-US").NumberFormat.CurrencySymbol);
        Assert.Equal("M/d/yyyy", CultureInfo.GetCultureInfo("en-US").DateTimeFormat.ShortDatePattern);
        Assert.Equal([3], CultureInfo.GetCultureInfo("en-US").NumberFormat.NumberGroupSizes);
    }

    [Fact]
    public void Each_combination_is_built_once()
    {
        var first = ComposedCulture.Create("en-GB", "GBP", DateFormatStyle.Iso);

        Assert.Same(first, ComposedCulture.Create("en-GB", "GBP", DateFormatStyle.Iso));
        Assert.Same(first, ComposedCulture.Create("EN-gb", "gbp", DateFormatStyle.Iso));
        Assert.NotSame(first, ComposedCulture.Create("en-GB", "GBP", DateFormatStyle.DayMonthYear));
        Assert.NotSame(first, ComposedCulture.Create("en-GB", "EUR", DateFormatStyle.Iso));
        Assert.NotSame(first, ComposedCulture.Create("en-GB", "GBP", DateFormatStyle.Iso, DigitGrouping.Lakh));
    }

    [Theory]
    [InlineData("en-PK", true)]
    [InlineData("ur-PK", true)]
    [InlineData("en-US", true)]
    [InlineData("en", false)]
    [InlineData("EN-pk", false)]
    [InlineData("xx-ZZ", false)]
    [InlineData(null, false)]
    public void Only_a_specific_culture_as_dotnet_spells_it_is_known(string? name, bool known)
    {
        Assert.Equal(known, ComposedCulture.IsKnownCulture(name));
    }

    [Fact]
    public void Formatting_with_the_composed_culture_is_safe_across_threads()
    {
        var results = new string[64];

        Parallel.For(0, results.Length, i => results[i] = 1234.5m.ToString("C", ComposedCulture.Create("en-US", "PKR")));

        Assert.All(results, result => Assert.Equal("PKR 1,234.50", result));
    }
}
