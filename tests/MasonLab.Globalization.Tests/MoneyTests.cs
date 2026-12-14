using System.Globalization;

namespace MasonLab.Globalization.Tests;

/// <summary>
/// Amounts round and convert by the ISO minor units, read the same in a record whatever the culture, and read as the
/// reader's pages show them on request.
/// </summary>
public sealed class MoneyTests
{
    [Theory]
    [InlineData("2500.0000", "PKR", "2,500.00 PKR")]
    [InlineData("1234.5", "EUR", "1,234.50 EUR")]
    [InlineData("0", "USD", "0.00 USD")]
    [InlineData("-34.5", "USD", "-34.50 USD")]
    [InlineData("1500", "JPY", "1,500 JPY")]
    [InlineData("12.3456", "KWD", "12.346 KWD")]
    [InlineData("0.005", "EUR", "0.01 EUR")]
    [InlineData("209090.7", "pkr", "209,090.70 PKR")]
    public void A_record_states_the_amount_in_the_minor_units_and_the_invariant_culture(string amount, string currency, string expected)
    {
        Assert.Equal(expected, Money.FormatInvariant(Parse(amount), currency));
    }

    [Fact]
    public void A_record_reads_the_same_in_a_de_DE_thread()
    {
        var before = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

            Assert.Equal("1,234.50 EUR", Money.FormatInvariant(1234.5m, "EUR"));
            Assert.Equal("1,235 JPY", Money.FormatInvariant(1234.5m, "JPY"));
            Assert.Equal("1.234,50 EUR", Money.Format(1234.5m, "EUR", CultureInfo.CurrentCulture));
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }

    [Fact]
    public void Format_uses_the_given_cultures_separators_and_grouping()
    {
        Assert.Equal("1.234,50 PKR", Money.Format(1234.5m, "PKR", CultureInfo.GetCultureInfo("de-DE")));
        Assert.Equal("1,23,45,678.00 PKR", Money.Format(12345678m, "PKR", ComposedCulture.Create("en-PK", "PKR", grouping: DigitGrouping.Lakh)));
    }

    [Theory]
    [InlineData("149", "USD", "en-US", "$149.00")]
    [InlineData("209090.7", "PKR", "en-US", "PKR 209,090.70")]
    [InlineData("1234.5", "GBP", "en-GB", "£1,234.50")]
    [InlineData("1234.5", "EUR", "de-DE", "1.234,50 €")]
    [InlineData("1234.5", "JPY", "en-US", "JPY 1,235")]
    public void FormatLocal_reads_as_the_readers_pages_show_it(string amount, string currency, string culture, string expected)
    {
        var before = CultureInfo.CurrentCulture;
        try
        {
            // The current culture is not the reader's: the one passed wins.
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Assert.Equal(expected, Money.FormatLocal(Parse(amount), currency, CultureInfo.GetCultureInfo(culture)));
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }

    [Theory]
    [InlineData("2.345", "PKR", "2.35")]
    [InlineData("-2.345", "PKR", "-2.35")]
    [InlineData("2.5", "JPY", "3")]
    [InlineData("1.2345", "KWD", "1.235")]
    [InlineData("1.23455", "CLF", "1.2346")]
    public void Round_goes_half_away_from_zero_by_default(string amount, string currency, string expected)
    {
        Assert.Equal(Parse(expected), Money.Round(Parse(amount), currency));
    }

    [Fact]
    public void Round_takes_another_midpoint_rule()
    {
        Assert.Equal(2.34m, Money.Round(2.345m, "PKR", MidpointRounding.ToEven));
    }

    [Theory]
    [InlineData("209090.70", "PKR", 20909070)]
    [InlineData("1500", "JPY", 1500)]
    [InlineData("1.2345", "KWD", 1235)]
    [InlineData("-0.005", "USD", -1)]
    [InlineData("1.5", "IQD", 1500)]
    public void Minor_units_round_trip(string amount, string currency, long minor)
    {
        Assert.Equal(minor, Money.ToMinorUnits(Parse(amount), currency));
        Assert.Equal(Money.Round(Parse(amount), currency), Money.FromMinorUnits(minor, currency));
    }

    [Theory]
    [InlineData(20909070, "PKR", "209090.70")]
    [InlineData(1500, "JPY", "1500")]
    [InlineData(1235, "KWD", "1.235")]
    [InlineData(500, "USD", "5.00")]
    public void An_amount_from_minor_units_keeps_the_currencys_scale(long minor, string currency, string expected)
    {
        Assert.Equal(expected, Money.FromMinorUnits(minor, currency).ToString(CultureInfo.InvariantCulture));
    }

    [Fact]
    public void An_amount_too_large_for_minor_units_throws()
    {
        Assert.Throws<OverflowException>(() => Money.ToMinorUnits(decimal.MaxValue / 10, "USD"));
    }

    [Fact]
    public void An_unlisted_code_throws_instead_of_guessing_two_decimals()
    {
        Assert.Throws<ArgumentException>(() => Money.Round(1m, "ABC"));
        Assert.Throws<ArgumentException>(() => Money.ToMinorUnits(1m, "XAU"));
        Assert.Throws<ArgumentException>(() => Money.FormatInvariant(1m, "PK"));
    }

    private static decimal Parse(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
