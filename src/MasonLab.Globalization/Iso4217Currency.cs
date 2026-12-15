namespace MasonLab.Globalization;

/// <summary>A currency or fund in ISO 4217 list one. Instances come from <see cref="Iso4217"/>; each code has one.</summary>
public sealed class Iso4217Currency
{
    internal Iso4217Currency(string code, int number, int minorUnits, string englishName, bool isFund)
    {
        Code = code;
        Number = number;
        MinorUnits = minorUnits;
        EnglishName = englishName;
        IsFund = isFund;
    }

    /// <summary>The three-letter alphabetic code, upper case, such as <c>PKR</c>.</summary>
    public string Code { get; }

    /// <summary>The numeric code, such as 586 for <c>PKR</c>.</summary>
    public int Number { get; }

    /// <summary>
    /// Digits after the decimal point in the minor unit: 2 for <c>PKR</c> (paisa), 0 for <c>JPY</c>, 3 for <c>KWD</c>.
    /// This is what payment providers and ledgers count in.
    /// </summary>
    public int MinorUnits { get; }

    /// <summary>The English name ISO uses, such as "Pakistan Rupee".</summary>
    public string EnglishName { get; }

    /// <summary>True for a fund code (such as <c>CLF</c> or <c>USN</c>) rather than a circulating currency.</summary>
    public bool IsFund { get; }

    /// <summary>The code.</summary>
    /// <returns>Such as <c>PKR</c>.</returns>
    public override string ToString() => Code;
}
