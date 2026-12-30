using System.Globalization;

namespace Enigma.Avalonia.Desktop.Controls.Editors;

/// <summary>
/// An editor for <see cref="decimal"/> values. Parses numeric input using invariant culture
/// and formats the value with an optional <see cref="BaseEditor{T}.FormatString"/>.
/// </summary>
public class DecimalEditor : BaseEditor<decimal>
{
    /// <summary>
    /// Attempts to parse <paramref name="text"/> as a <see cref="decimal"/> using invariant culture.
    /// Accepts standard numeric notation with a decimal point, and thousands separators that group three
    /// digits: <c>1,999.99</c> is a number, <c>1,5</c> is not.
    /// </summary>
    /// <param name="text">The text to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> if parsing succeeded; otherwise <see langword="false"/>.</returns>
    protected override bool TryParse(string? text, out decimal result)
    {
        return InvariantNumber.TryParse(text, NumberStyles.Number, FormatString, SeparatorsAreRendered, out result);
    }

    /// <summary>
    /// Formats <paramref name="value"/> as a string using <see cref="BaseEditor{T}.FormatString"/> when set,
    /// or invariant culture default formatting otherwise.
    /// </summary>
    /// <param name="value">The value to format.</param>
    /// <returns>The formatted string representation of <paramref name="value"/>.</returns>
    protected override string FormatValue(decimal value)
    {
        if (!string.IsNullOrEmpty(FormatString))
            return value.ToString(FormatString, CultureInfo.InvariantCulture);

        return value.ToString(CultureInfo.InvariantCulture);
    }
}
