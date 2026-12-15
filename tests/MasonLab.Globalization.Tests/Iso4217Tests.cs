using System.Globalization;

namespace MasonLab.Globalization.Tests;

/// <summary>The built-in ISO 4217 table: listed codes, minor units, normalisation.</summary>
public sealed class Iso4217Tests
{
    [Theory]
    [InlineData("PKR", 586, 2, "Pakistan Rupee")]
    [InlineData("USD", 840, 2, "US Dollar")]
    [InlineData("JPY", 392, 0, "Yen")]
    [InlineData("KWD", 414, 3, "Kuwaiti Dinar")]
    [InlineData("IQD", 368, 3, "Iraqi Dinar")]
    [InlineData("CLF", 990, 4, "Unidad de Fomento")]
    [InlineData("XCG", 532, 2, "Caribbean Guilder")]
    [InlineData("ANG", 532, 2, "Netherlands Antillean Guilder")]
    [InlineData("BGN", 975, 2, "Bulgarian Lev")]
    public void A_listed_code_carries_its_number_minor_units_and_name(string code, int number, int minorUnits, string name)
    {
        var currency = Iso4217.Get(code);

        Assert.Equal(code, currency.Code);
        Assert.Equal(number, currency.Number);
        Assert.Equal(minorUnits, currency.MinorUnits);
        Assert.Equal(name, currency.EnglishName);
        Assert.Equal(code, currency.ToString());
    }

    [Theory]
    [InlineData("PKR", true)]
    [InlineData("pkr", false)]
    [InlineData(" PKR", false)]
    [InlineData("XYZ", false)]
    [InlineData("XAU", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsCode_accepts_only_the_exact_listed_spelling(string? code, bool expected)
    {
        Assert.Equal(expected, Iso4217.IsCode(code));
    }

    [Theory]
    [InlineData(" pkr ", "PKR")]
    [InlineData("Usd", "USD")]
    public void TryNormalize_trims_and_upper_cases_a_listed_code(string input, string expected)
    {
        Assert.True(Iso4217.TryNormalize(input, out var code));
        Assert.Equal(expected, code);
    }

    [Theory]
    [InlineData("ABC")]
    [InlineData("PK")]
    [InlineData("")]
    [InlineData(null)]
    public void TryNormalize_rejects_anything_else(string? input)
    {
        Assert.False(Iso4217.TryNormalize(input, out var code));
        Assert.Null(code);
    }

    [Fact]
    public void Every_entry_is_unique_ordered_and_well_formed()
    {
        Assert.True(Iso4217.All.Count > 150);
        Assert.Equal(Iso4217.All.Select(c => c.Code).Order(StringComparer.Ordinal), Iso4217.All.Select(c => c.Code));
        Assert.Equal(Iso4217.All.Count, Iso4217.All.Select(c => c.Code).Distinct().Count());
        Assert.All(Iso4217.All, currency =>
        {
            Assert.Matches("^[A-Z]{3}$", currency.Code);
            Assert.InRange(currency.MinorUnits, 0, 4);
            Assert.InRange(currency.Number, 1, 999);
            Assert.False(string.IsNullOrWhiteSpace(currency.EnglishName));
        });
        Assert.Contains(Iso4217.All, currency => currency is { Code: "USN", IsFund: true });
        Assert.DoesNotContain(Iso4217.All, currency => currency.Code is "XAU" or "XDR" or "XXX" or "XTS");
    }

    [Fact]
    public void Every_currency_a_region_uses_today_is_listed()
    {
        // Guards the table against the culture data on the machine running the tests: a region's currency that is
        // missing here means the ISO list is out of date.
        var used = CultureInfo.GetCultures(CultureTypes.SpecificCultures)
            .Where(culture => culture.Name.Split('-')[^1] is { Length: 2 } region && region.All(char.IsAsciiLetter))
            .Select(culture => new RegionInfo(culture.Name).ISOCurrencySymbol)
            .Where(code => code.Length == 3)
            .Distinct()
            .Order(StringComparer.Ordinal);

        Assert.All(used, code => Assert.True(Iso4217.IsCode(code), $"{code} is used by a region but missing from the table."));
    }

    [Fact]
    public void The_list_date_is_known()
    {
        Assert.True(Iso4217.ListPublished >= new DateOnly(2024, 6, 25));
    }
}
