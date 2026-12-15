using System.Globalization;

namespace MasonLab.Globalization;

/// <summary>
/// Rounding, minor-unit conversion and formatting of <see cref="decimal"/> amounts by ISO 4217 code. Every method takes
/// the code in any letter case and throws <see cref="ArgumentException"/> for a code that is not listed, rather than
/// guessing two decimals.
/// </summary>
public static class Money
{
    /// <summary>Rounds to the currency's minor unit, a half away from zero by default (never to even).</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The ISO 4217 code.</param>
    /// <param name="mode">How a midpoint rounds.</param>
    /// <returns>The rounded amount: 2.345 PKR is 2.35, 1234.5 JPY is 1235.</returns>
    public static decimal Round(decimal amount, string currency, MidpointRounding mode = MidpointRounding.AwayFromZero) =>
        Math.Round(amount, Iso4217.MinorUnits(currency), mode);

    /// <summary>The amount in the currency's minor units (paisa, cents, fils), as payment providers take it; rounded first.</summary>
    /// <param name="amount">The amount, such as 209090.70.</param>
    /// <param name="currency">The ISO 4217 code, such as <c>PKR</c>.</param>
    /// <returns>The count of minor units, such as 20909070.</returns>
    /// <exception cref="OverflowException">The amount does not fit in a <see cref="long"/> of minor units.</exception>
    public static long ToMinorUnits(decimal amount, string currency) =>
        decimal.ToInt64(Round(amount, currency) * Scale(currency));

    /// <summary>An amount a provider states in minor units, as a decimal amount.</summary>
    /// <param name="minorUnits">The count of minor units, such as 20909070.</param>
    /// <param name="currency">The ISO 4217 code, such as <c>PKR</c>.</param>
    /// <returns>The amount with the currency's scale, such as 209090.70 (not 209090.7).</returns>
    public static decimal FromMinorUnits(long minorUnits, string currency) =>
        minorUnits * new decimal(1, 0, 0, isNegative: false, scale: (byte)Iso4217.MinorUnits(currency));

    /// <summary>
    /// The amount and code as a record states them, the same whatever culture the code runs in: grouped, with the
    /// currency's minor units, invariant separators and the code after ("209,090.70 PKR"). For logs, audit trails,
    /// exports and anything stored.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The ISO 4217 code.</param>
    /// <returns>Such as "209,090.70 PKR" or "1,235 JPY".</returns>
    public static string FormatInvariant(decimal amount, string currency) => Format(amount, currency, CultureInfo.InvariantCulture);

    /// <summary>
    /// The amount and code with a culture's separators and the code after: "209,090.70 PKR" in <c>en-PK</c>,
    /// "209.090,70 PKR" in <c>de-DE</c>. For tables and statements that list several currencies.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The ISO 4217 code.</param>
    /// <param name="provider">The culture; the current culture when null.</param>
    /// <returns>The formatted amount and code.</returns>
    public static string Format(decimal amount, string currency, IFormatProvider? provider = null)
    {
        var listed = Iso4217.Get(currency);
        var rounded = Math.Round(amount, listed.MinorUnits, MidpointRounding.AwayFromZero);
        return string.Create(provider, $"{rounded.ToString("N" + listed.MinorUnits.ToString(CultureInfo.InvariantCulture), provider ?? CultureInfo.CurrentCulture)} {listed.Code}");
    }

    /// <summary>
    /// The amount as a person in <paramref name="culture"/> reads it: the culture's currency format, with its own symbol
    /// when its region uses the currency ("Rs209,090.70" in <c>en-PK</c>), else the spaced code ("PKR 209,090.70" in
    /// <c>en-US</c>). The same as <c>amount.ToString("C", ComposedCulture.Create(culture.Name, currency))</c>.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The ISO 4217 code.</param>
    /// <param name="culture">The reader's culture; the current culture when null.</param>
    /// <returns>The formatted amount.</returns>
    public static string FormatLocal(decimal amount, string currency, CultureInfo? culture = null)
    {
        var code = Iso4217.Get(currency).Code;
        var composed = ComposedCulture.CreateOrDefault((culture ?? CultureInfo.CurrentCulture).Name, code);
        return Round(amount, code).ToString("C", composed);
    }

    private static decimal Scale(string currency) => Iso4217.MinorUnits(currency) switch
    {
        0 => 1m,
        1 => 10m,
        2 => 100m,
        3 => 1_000m,
        _ => 10_000m,
    };
}
