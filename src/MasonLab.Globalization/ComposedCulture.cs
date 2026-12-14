using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace MasonLab.Globalization;

/// <summary>
/// Composes a culture, a currency, a date style and a digit grouping into one read-only <see cref="CultureInfo"/>, so
/// <c>ToString("C")</c>, <c>ToString("d")</c>, string interpolation, Razor and any PDF or email renderer that takes an
/// <see cref="IFormatProvider"/> format the way a tenant, an organization or a user chose.
/// </summary>
/// <remarks>
/// <para>
/// The currency keeps the culture's own symbol when the culture's region uses it (<c>en-PK</c> with <c>PKR</c> reads
/// "Rs"). Otherwise the ISO code replaces the symbol, since the symbol would name the region's currency
/// (<c>en-US</c> with <c>PKR</c> reads "PKR 1,234.50", never "$1,234.50"), and the code is spaced from the amount.
/// </para>
/// <para>
/// Amounts show the digits people read for the currency, from the system's culture data (CLDR). For the minor units a
/// ledger or payment provider counts in, use <see cref="Iso4217"/> and <see cref="Money"/>.
/// </para>
/// <para>One shared instance is built per combination, so calling this per request or per message is cheap.</para>
/// </remarks>
public static class ComposedCulture
{
    /// <summary>The culture <see cref="CreateOrDefault"/> uses for an unknown culture name.</summary>
    public const string DefaultCultureName = "en-US";

    /// <summary>The currency <see cref="CreateOrDefault"/> uses for an unknown currency code.</summary>
    public const string DefaultCurrency = "USD";

    // Far above the combinations an application stores; past it a culture is still built, just not kept.
    private const int MaxCachedCultures = 512;

    // An ISO code beside the amount needs a space wherever the culture glues its symbol on ("$n" -> "USD n"). Indexed by
    // NumberFormatInfo.CurrencyPositivePattern and CurrencyNegativePattern; already spaced patterns map to themselves.
    private static readonly int[] SpacedPositivePattern = [2, 3, 2, 3];

    private static readonly int[] SpacedNegativePattern = [14, 9, 12, 11, 15, 8, 13, 10, 8, 9, 10, 11, 12, 13, 14, 15, 16];

    private static readonly ConcurrentDictionary<(string Culture, string Currency, DateFormatStyle DateFormat, DigitGrouping Grouping), CultureInfo> Built = new();

    private static readonly Lazy<FrozenDictionary<string, CultureInfo>> Cultures = new(() => CultureInfo
        .GetCultures(CultureTypes.SpecificCultures)
        .Where(culture => culture.Name.Length > 0)
        .DistinctBy(culture => culture.Name, StringComparer.OrdinalIgnoreCase)
        .ToFrozenDictionary(culture => culture.Name, StringComparer.OrdinalIgnoreCase));

    // ISO code -> the digits the system's culture data shows for it, from the regions that use each currency.
    private static readonly Lazy<FrozenDictionary<string, int>> DisplayDigits = new(() => Cultures.Value.Values
        .Select(culture => (Region: RegionOf(culture), culture.NumberFormat.CurrencyDecimalDigits))
        .Where(entry => entry.Region is { ISOCurrencySymbol.Length: 3 })
        .DistinctBy(entry => entry.Region!.ISOCurrencySymbol, StringComparer.Ordinal)
        .ToFrozenDictionary(entry => entry.Region!.ISOCurrencySymbol, entry => entry.CurrencyDecimalDigits, StringComparer.Ordinal));

    /// <summary>True for a specific culture name as .NET spells it, such as <c>en-PK</c>. A neutral <c>en</c> has no region.</summary>
    /// <param name="name">The culture name.</param>
    /// <returns>True when the system knows the culture and the name matches its spelling exactly.</returns>
    public static bool IsKnownCulture([NotNullWhen(true)] string? name) =>
        name is not null && Cultures.Value.TryGetValue(name, out var culture) && string.Equals(culture.Name, name, StringComparison.Ordinal);

    /// <summary>Composes a read-only culture.</summary>
    /// <param name="cultureName">A specific culture, such as <c>en-PK</c> or <c>ur-PK</c>, in any letter case.</param>
    /// <param name="currency">An ISO 4217 code, such as <c>PKR</c>, in any letter case.</param>
    /// <param name="dateFormat">How the short date reads.</param>
    /// <param name="grouping">How digits are grouped.</param>
    /// <returns>The shared read-only culture for the combination.</returns>
    /// <exception cref="ArgumentException">The culture or the currency is unknown, or an enum value is undefined.</exception>
    public static CultureInfo Create(string cultureName, string currency, DateFormatStyle dateFormat = DateFormatStyle.Culture, DigitGrouping grouping = DigitGrouping.Culture)
    {
        ArgumentNullException.ThrowIfNull(cultureName);
        ArgumentNullException.ThrowIfNull(currency);
        if (!Cultures.Value.TryGetValue(cultureName, out var culture))
        {
            throw new ArgumentException($"'{cultureName}' is not a specific culture this system knows.", nameof(cultureName));
        }

        var code = Iso4217.Get(currency).Code;
        if (!Enum.IsDefined(dateFormat))
        {
            throw new ArgumentOutOfRangeException(nameof(dateFormat), dateFormat, "Undefined date format.");
        }

        if (!Enum.IsDefined(grouping))
        {
            throw new ArgumentOutOfRangeException(nameof(grouping), grouping, "Undefined digit grouping.");
        }

        return GetOrBuild(culture, code, dateFormat, grouping);
    }

    /// <summary>Composes a read-only culture, or reports that a part is unknown.</summary>
    /// <param name="cultureName">A specific culture, such as <c>en-PK</c>, in any letter case.</param>
    /// <param name="currency">An ISO 4217 code, such as <c>PKR</c>, in any letter case.</param>
    /// <param name="dateFormat">How the short date reads.</param>
    /// <param name="grouping">How digits are grouped.</param>
    /// <param name="culture">The shared read-only culture for the combination.</param>
    /// <returns>True when every part is known.</returns>
    public static bool TryCreate(string? cultureName, string? currency, DateFormatStyle dateFormat, DigitGrouping grouping, [NotNullWhen(true)] out CultureInfo? culture)
    {
        culture = null;
        if (cultureName is null || !Cultures.Value.TryGetValue(cultureName, out var source) || !Iso4217.TryGet(currency, out var code)
            || !Enum.IsDefined(dateFormat) || !Enum.IsDefined(grouping))
        {
            return false;
        }

        culture = GetOrBuild(source, code.Code, dateFormat, grouping);
        return true;
    }

    /// <summary>
    /// Composes a read-only culture from stored settings that may be stale: an unknown culture falls back to
    /// <see cref="DefaultCultureName"/> (or the invariant culture where the system has no culture data), an unknown
    /// currency to <see cref="DefaultCurrency"/>, and an undefined style to the culture's own. A bad row never stops a
    /// page, a document or an email from rendering.
    /// </summary>
    /// <param name="cultureName">A culture name, possibly unknown.</param>
    /// <param name="currency">An ISO 4217 code, possibly unknown.</param>
    /// <param name="dateFormat">How the short date reads.</param>
    /// <param name="grouping">How digits are grouped.</param>
    /// <returns>The shared read-only culture for the combination.</returns>
    public static CultureInfo CreateOrDefault(string? cultureName, string? currency, DateFormatStyle dateFormat = DateFormatStyle.Culture, DigitGrouping grouping = DigitGrouping.Culture)
    {
        var culture = cultureName is not null && Cultures.Value.TryGetValue(cultureName, out var known) ? known : Fallback();
        var code = Iso4217.TryGet(currency, out var listed) ? listed.Code : DefaultCurrency;
        return GetOrBuild(
            culture,
            code,
            Enum.IsDefined(dateFormat) ? dateFormat : DateFormatStyle.Culture,
            Enum.IsDefined(grouping) ? grouping : DigitGrouping.Culture);
    }

    private static CultureInfo GetOrBuild(CultureInfo culture, string currency, DateFormatStyle dateFormat, DigitGrouping grouping)
    {
        var key = (culture.Name, currency, dateFormat, grouping);
        if (Built.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var built = Build(culture, currency, dateFormat, grouping);
        return Built.Count < MaxCachedCultures ? Built.GetOrAdd(key, built) : built;
    }

    private static CultureInfo Build(CultureInfo source, string currency, DateFormatStyle dateFormat, DigitGrouping grouping)
    {
        var culture = (CultureInfo)source.Clone();
        var number = culture.NumberFormat;

        if (!string.Equals(RegionOf(source)?.ISOCurrencySymbol, currency, StringComparison.Ordinal))
        {
            number.CurrencySymbol = currency;
            number.CurrencyDecimalDigits = DisplayDigits.Value.TryGetValue(currency, out var digits) ? digits : Iso4217.MinorUnits(currency);
            number.CurrencyPositivePattern = SpacedPositivePattern[number.CurrencyPositivePattern];
            number.CurrencyNegativePattern = SpacedNegativePattern[number.CurrencyNegativePattern];
        }

        if (GroupSizes(grouping) is { } sizes)
        {
            number.NumberGroupSizes = sizes;
            number.CurrencyGroupSizes = sizes;
            number.PercentGroupSizes = sizes;
        }

        if (DatePattern(dateFormat) is { } pattern)
        {
            culture.DateTimeFormat.ShortDatePattern = pattern;
        }

        return CultureInfo.ReadOnly(culture);
    }

    private static CultureInfo Fallback()
    {
        if (Cultures.Value.TryGetValue(DefaultCultureName, out var culture))
        {
            return culture;
        }

        // Invariant globalization mode: no culture data at all, so numbers read the invariant way.
        return CultureInfo.InvariantCulture;
    }

    private static int[]? GroupSizes(DigitGrouping grouping) => grouping switch
    {
        DigitGrouping.Thousands => [3],
        DigitGrouping.Lakh => [3, 2],
        _ => null,
    };

    // A chosen format keeps its own separators whatever the culture; Culture keeps the culture's short date.
    private static string? DatePattern(DateFormatStyle dateFormat) => dateFormat switch
    {
        DateFormatStyle.Iso => "yyyy'-'MM'-'dd",
        DateFormatStyle.DayMonthYear => "dd'/'MM'/'yyyy",
        DateFormatStyle.MonthDayYear => "MM'/'dd'/'yyyy",
        DateFormatStyle.DayMonthNameYear => "d MMM yyyy",
        _ => null,
    };

    // Only a two-letter region names a country with a currency (en-150, Europe, has none).
    private static RegionInfo? RegionOf(CultureInfo culture)
    {
        if (culture.Name.Split('-')[^1] is not { Length: 2 } region || !region.All(char.IsAsciiLetter))
        {
            return null;
        }

        try
        {
            return new RegionInfo(culture.Name);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
