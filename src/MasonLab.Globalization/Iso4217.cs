using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;

namespace MasonLab.Globalization;

/// <summary>
/// ISO 4217 currency codes and their minor units, from a table built into the package. It does not depend on the
/// operating system's culture data, so it also works with <c>InvariantGlobalization</c> enabled (containers, AOT).
/// </summary>
public static partial class Iso4217
{
    // Built here, not in the generated file, so the fields initialise in this order.
    private static readonly Iso4217Currency[] Table = CreateTable();

    private static readonly FrozenDictionary<string, Iso4217Currency> ByCode =
        Table.ToFrozenDictionary(currency => currency.Code, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The publication date of the ISO 4217 list the table was built from. Currencies change a few times a year; a
    /// package update brings the new list.
    /// </summary>
    public static DateOnly ListPublished => Published;

    /// <summary>Every currency and fund in the table, ordered by code.</summary>
    public static IReadOnlyList<Iso4217Currency> All { get; } = Table;

    /// <summary>True when <paramref name="code"/> is a listed code spelled exactly as ISO does: three upper-case letters.</summary>
    /// <param name="code">The code to check.</param>
    /// <returns>True for <c>PKR</c>; false for <c>pkr</c>, <c> PKR</c>, <c>XYZ</c> and null.</returns>
    public static bool IsCode([NotNullWhen(true)] string? code) =>
        code is { Length: 3 } && ByCode.TryGetValue(code, out var currency) && string.Equals(currency.Code, code, StringComparison.Ordinal);

    /// <summary>Looks up a code in any letter case.</summary>
    /// <param name="code">The code, such as <c>PKR</c> or <c>pkr</c>.</param>
    /// <param name="currency">The currency, when the code is listed.</param>
    /// <returns>True when the code is listed.</returns>
    public static bool TryGet([NotNullWhen(true)] string? code, [NotNullWhen(true)] out Iso4217Currency? currency)
    {
        currency = null;
        return code is { Length: 3 } && ByCode.TryGetValue(code, out currency);
    }

    /// <summary>Looks up a code in any letter case.</summary>
    /// <param name="code">The code, such as <c>PKR</c> or <c>pkr</c>.</param>
    /// <returns>The currency.</returns>
    /// <exception cref="ArgumentException">The code is not in the table.</exception>
    public static Iso4217Currency Get(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return TryGet(code, out var currency)
            ? currency
            : throw new ArgumentException($"'{code}' is not an ISO 4217 currency code.", nameof(code));
    }

    /// <summary>
    /// The stored form of user input: trimmed and upper case, when it names a listed currency. Use it before saving a
    /// code a person typed or picked.
    /// </summary>
    /// <param name="input">The input, such as <c>" pkr "</c>.</param>
    /// <param name="code">The upper-case code, such as <c>PKR</c>.</param>
    /// <returns>True when the input names a listed currency.</returns>
    public static bool TryNormalize(string? input, [NotNullWhen(true)] out string? code)
    {
        code = TryGet(input?.Trim(), out var currency) ? currency.Code : null;
        return code is not null;
    }

    /// <summary>The minor units of a currency: 2 for <c>PKR</c>, 0 for <c>JPY</c>, 3 for <c>KWD</c>.</summary>
    /// <param name="code">The code in any letter case.</param>
    /// <returns>Digits after the decimal point in the minor unit.</returns>
    /// <exception cref="ArgumentException">The code is not in the table.</exception>
    public static int MinorUnits(string code) => Get(code).MinorUnits;
}
