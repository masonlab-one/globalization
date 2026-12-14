using System.Globalization;

namespace MasonLab.Globalization.InvariantTests;

/// <summary>
/// With <c>InvariantGlobalization</c> on there is no culture data: currency codes, minor units and invariant records
/// still work, and stored settings still render instead of throwing.
/// </summary>
public sealed class InvariantModeTests
{
    [Fact]
    public void The_process_really_runs_without_culture_data()
    {
        Assert.Throws<CultureNotFoundException>(() => CultureInfo.GetCultureInfo("en-PK"));
    }

    [Fact]
    public void Codes_and_minor_units_come_from_the_built_in_table()
    {
        Assert.True(Iso4217.IsCode("PKR"));
        Assert.Equal(3, Iso4217.MinorUnits("KWD"));
        Assert.Equal(20909070, Money.ToMinorUnits(209090.70m, "PKR"));
    }

    [Fact]
    public void Records_read_the_same()
    {
        Assert.Equal("209,090.70 PKR", Money.FormatInvariant(209090.7m, "PKR"));
        Assert.Equal("1,235 JPY", Money.FormatInvariant(1234.5m, "JPY"));
    }

    [Fact]
    public void A_stored_culture_falls_back_to_the_invariant_culture_with_the_spaced_code()
    {
        var culture = ComposedCulture.CreateOrDefault("en-PK", "PKR", DateFormatStyle.Iso, DigitGrouping.Lakh);

        Assert.Equal("PKR 12,34,567.50", 1234567.5m.ToString("C", culture));
        Assert.Equal("2026-10-15", new DateTime(2026, 10, 15, 0, 0, 0, DateTimeKind.Utc).ToString("d", culture));
        Assert.Equal("JPY 1,235", 1234.5m.ToString("C", ComposedCulture.CreateOrDefault(null, "JPY")));
    }

    [Fact]
    public void A_strict_create_reports_the_missing_culture()
    {
        Assert.False(ComposedCulture.IsKnownCulture("en-PK"));
        Assert.Throws<ArgumentException>(() => ComposedCulture.Create("en-PK", "PKR"));
    }

    [Fact]
    public void Digits_convert_without_culture_data()
    {
        Assert.Equal("1234", Digits.ToAscii("۱۲۳۴"));
        Assert.Equal("۱۲۳۴", Digits.ToScript("1234", Digits.ExtendedArabicIndicZero));
    }
}
