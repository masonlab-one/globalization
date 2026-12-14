using System.Globalization;

namespace MasonLab.Globalization.Tests;

/// <summary>Digits in other scripts convert to ASCII for parsing, and ASCII digits convert to a script for display.</summary>
public sealed class DigitsTests
{
    [Theory]
    [InlineData("۱۲۳۴٫۵۰", "1234٫50")]
    [InlineData("١٢٣", "123")]
    [InlineData("१२३", "123")]
    [InlineData("Rs ۵۰۰", "Rs 500")]
    [InlineData("1234", "1234")]
    [InlineData("", "")]
    public void ToAscii_turns_any_decimal_digit_into_ascii(string text, string expected)
    {
        Assert.Equal(expected, Digits.ToAscii(text));
    }

    [Fact]
    public void Urdu_keyboard_input_parses_after_ToAscii()
    {
        var amount = decimal.Parse(Digits.ToAscii("۲۰۹۰۹۰.۷۰"), NumberStyles.Number, CultureInfo.GetCultureInfo("ur-PK"));

        Assert.Equal(209090.70m, amount);
    }

    [Fact]
    public void ToAscii_leaves_text_without_other_digits_as_the_same_instance()
    {
        const string text = "PKR 1,234.50";

        Assert.Same(text, Digits.ToAscii(text));
    }

    [Theory]
    [InlineData(Digits.ExtendedArabicIndicZero, "Rs ۱,۲۳۴.۵۰")]
    [InlineData(Digits.ArabicIndicZero, "Rs ١,٢٣٤.٥٠")]
    [InlineData(Digits.DevanagariZero, "Rs १,२३४.५०")]
    [InlineData('0', "Rs 1,234.50")]
    public void ToScript_writes_ascii_digits_in_the_chosen_script(char zero, string expected)
    {
        Assert.Equal(expected, Digits.ToScript("Rs 1,234.50", zero));
    }

    [Fact]
    public void ToScript_rejects_a_character_that_is_not_a_zero()
    {
        Assert.Throws<ArgumentException>(() => Digits.ToScript("1", '۱'));
        Assert.Throws<ArgumentException>(() => Digits.ToScript("1", 'a'));
    }

    [Fact]
    public void ToNative_uses_the_cultures_native_digits()
    {
        var persian = CultureInfo.GetCultureInfo("fa-IR");
        var expected = Digits.ToScript("123", persian.NumberFormat.NativeDigits[0][0]);

        Assert.Equal(expected, Digits.ToNative("123", persian));
        Assert.Equal("123", Digits.ToNative("123", CultureInfo.GetCultureInfo("en-PK")));
    }

    [Fact]
    public void Round_trip_through_a_script_and_back()
    {
        var text = 1234567.89m.ToString("N2", CultureInfo.InvariantCulture);

        Assert.Equal(text, Digits.ToAscii(Digits.ToScript(text, Digits.ExtendedArabicIndicZero)));
    }
}
