namespace MasonLab.Globalization;

/// <summary>How a composed culture groups the digits of numbers and amounts.</summary>
public enum DigitGrouping
{
    /// <summary>The culture's own grouping. The default.</summary>
    Culture = 0,

    /// <summary>Groups of three: 1,234,567.</summary>
    Thousands = 1,

    /// <summary>
    /// The South Asian lakh and crore grouping: three digits, then twos (12,34,567). Common in Pakistan and India;
    /// <c>en-IN</c> uses it already, <c>en-PK</c> and <c>ur-PK</c> do not.
    /// </summary>
    Lakh = 2,
}
