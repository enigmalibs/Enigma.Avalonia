using System.Globalization;

namespace Enigma.Avalonia.Desktop.Controls.Editors;

/// <summary>
/// An editor for <see cref="ushort"/> (16-bit unsigned integer) values. Parses integer input using invariant culture
/// and formats the value with an optional <see cref="BaseEditor{T}.FormatString"/>.
/// </summary>
public class UShortEditor : BaseEditor<ushort>
{
    /// <summary>
    /// Attempts to parse <paramref name="text"/> as a <see cref="ushort"/> using invariant culture.
    /// </summary>
    /// <param name="text">The text to parse.</param>
    /// <param name="result">The parsed value when the method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> if parsing succeeded; otherwise <see langword="false"/>.</returns>
    protected override bool TryParse(string? text, out ushort result)
    {
        return InvariantNumber.TryParse(text, NumberStyles.Integer, FormatString, SeparatorsAreRendered, out result);
    }
}
