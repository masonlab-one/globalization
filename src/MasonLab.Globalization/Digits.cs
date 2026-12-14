using System.Globalization;

namespace MasonLab.Globalization;

/// <summary>
/// Converts between ASCII digits and other scripts' decimal digits. .NET formats numbers with ASCII digits whatever the
/// culture, and <c>decimal.Parse</c> rejects Urdu, Arabic or Devanagari digits typed on a phone keyboard.
/// </summary>
public static class Digits
{
    /// <summary>Zero in Extended Arabic-Indic digits (۰۱۲۳۴۵۶۷۸۹), used for Urdu, Persian, Pashto and Sindhi.</summary>
    public const char ExtendedArabicIndicZero = '۰';

    /// <summary>Zero in Arabic-Indic digits (٠١٢٣٤٥٦٧٨٩), used for Arabic.</summary>
    public const char ArabicIndicZero = '٠';

    /// <summary>Zero in Devanagari digits (०१२३४५६७८९), used for Hindi, Marathi and Nepali.</summary>
    public const char DevanagariZero = '०';

    /// <summary>
    /// Every decimal digit, in any script, as its ASCII digit; other characters unchanged. Run user input through it
    /// before parsing: "۱۲۳۴" becomes "1234".
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The text with ASCII digits.</returns>
    public static string ToAscii(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (!text.Any(c => c > '\u007F' && char.IsDigit(c)))
        {
            return text;
        }

        return string.Create(text.Length, text, static (span, source) =>
        {
            for (var i = 0; i < source.Length; i++)
            {
                var c = source[i];
                span[i] = c > '\u007F' && char.IsDigit(c) ? (char)('0' + CharUnicodeInfo.GetDecimalDigitValue(c)) : c;
            }
        });
    }

    /// <summary>ASCII digits as the digits of the script whose zero is <paramref name="zero"/>; other characters unchanged.</summary>
    /// <param name="text">The text, such as a formatted amount.</param>
    /// <param name="zero">The script's zero, such as <see cref="ExtendedArabicIndicZero"/>.</param>
    /// <returns>The text in that script's digits: "1,234" becomes "۱,۲۳۴".</returns>
    /// <exception cref="ArgumentException"><paramref name="zero"/> is not a decimal digit zero.</exception>
    public static string ToScript(string text, char zero)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (!char.IsDigit(zero) || CharUnicodeInfo.GetDecimalDigitValue(zero) != 0)
        {
            throw new ArgumentException($"U+{(int)zero:X4} is not a decimal digit zero.", nameof(zero));
        }

        return string.Create(text.Length, (text, zero), static (span, state) =>
        {
            for (var i = 0; i < state.text.Length; i++)
            {
                var c = state.text[i];
                span[i] = char.IsAsciiDigit(c) ? (char)(state.zero + (c - '0')) : c;
            }
        });
    }

    /// <summary>
    /// ASCII digits as the culture's native digits (<see cref="NumberFormatInfo.NativeDigits"/>): Arabic-Indic for
    /// <c>ar-SA</c>, Extended Arabic-Indic for <c>fa-IR</c>. Unchanged for a culture whose native digits are ASCII,
    /// which includes <c>ur-PK</c>; use <see cref="ToScript"/> to choose the script yourself.
    /// </summary>
    /// <param name="text">The text, such as a formatted amount.</param>
    /// <param name="culture">The culture.</param>
    /// <returns>The text in the culture's native digits.</returns>
    public static string ToNative(string text, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        var zero = culture.NumberFormat.NativeDigits[0];
        return zero.Length == 1 && zero[0] != '0' ? ToScript(text, zero[0]) : text;
    }
}
