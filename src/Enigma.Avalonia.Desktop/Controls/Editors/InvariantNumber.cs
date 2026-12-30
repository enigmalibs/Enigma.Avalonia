using System;
using System.Globalization;
using System.Numerics;

namespace Enigma.Avalonia.Desktop.Controls.Editors;

/// <summary>
/// Invariant-culture number parsing for the numeric editors, strict about group separators and limited to
/// finite numbers.
/// </summary>
/// <remarks>
/// .NET drops a group separator wherever it is, so a decimal comma changes the magnitude of the number:
/// <c>1,5</c> becomes 15. Here a separator somebody typed has to group three digits.
/// </remarks>
internal static class InvariantNumber
{
    /// <summary>
    /// Parses <paramref name="text"/>, refusing a group separator that groups anything but three digits.
    /// Group separators and a decimal point are accepted beyond <paramref name="styles"/> when
    /// <paramref name="format"/> writes them, so that an editor can read its own text.
    /// </summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="text">The text to parse.</param>
    /// <param name="styles">The notations to accept.</param>
    /// <param name="format">The editor's format string.</param>
    /// <param name="separatorsAreRendered">
    /// Whether every separator in <paramref name="text"/> was written by the editor. An edit moves the digits
    /// around those, so they are ignored: deleting a digit from <c>1,234.50</c> leaves <c>1,23.50</c>.
    /// </param>
    /// <param name="result">The number, when the method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> if <paramref name="text"/> is a finite number.</returns>
    public static bool TryParse<T>(string? text, NumberStyles styles, string? format, bool separatorsAreRendered, out T result)
        where T : struct, INumberBase<T>
    {
        if (text is not null && text.Contains(','))
        {
            if (separatorsAreRendered)
                text = text.Replace(",", string.Empty, StringComparison.Ordinal);
            else if (!GroupsByThree(text, acceptLeadingZero: Writes(',', T.Zero, format)))
            {
                result = default;
                return false;
            }
            else if (Writes(',', T.CreateSaturating(1000), format))
                styles |= NumberStyles.AllowThousands;
        }

        // An integer type accepts the point only when nothing but zeros follows it.
        if (Writes('.', T.Zero, format))
            styles |= NumberStyles.AllowDecimalPoint;

        // .NET also reads "NaN" and "Infinity", and turns a number too large for the type into an infinity. None
        // of them is a number somebody typed, and they slip through range checks.
        return T.TryParse(text, styles, CultureInfo.InvariantCulture, out result) && T.IsFinite(result);
    }

    /// <summary>Determines whether <paramref name="format"/> puts <paramref name="character"/> into <paramref name="sample"/>.</summary>
    /// <typeparam name="T">The number type.</typeparam>
    /// <param name="character">The character to look for.</param>
    /// <param name="sample">The number to format.</param>
    /// <param name="format">The format string.</param>
    /// <returns><see langword="true"/> if the formatted number contains the character.</returns>
    private static bool Writes<T>(char character, T sample, string? format)
        where T : struct, INumberBase<T>
        => !string.IsNullOrEmpty(format) && sample.ToString(format, CultureInfo.InvariantCulture).Contains(character);

    /// <summary>Determines whether the separators cut the integral digits into a first group of one to three, then groups of three.</summary>
    /// <param name="text">The text, holding at least one separator.</param>
    /// <param name="acceptLeadingZero">Whether the first group may start with a zero, as <c>0,500</c> does.</param>
    /// <returns><see langword="true"/> if every separator groups three digits.</returns>
    private static bool GroupsByThree(ReadOnlySpan<char> text, bool acceptLeadingZero)
    {
        var end = text.IndexOfAny('.', 'e', 'E');
        if (end >= 0)
        {
            if (text[end..].Contains(','))
                return false;
            text = text[..end];
        }

        var isFirst = true;
        foreach (Range range in text.Split(','))
        {
            // Signs and spaces are counted out; whether they are allowed there is for the parser to say.
            ReadOnlySpan<char> group = text[range].Trim().Trim("+-\u2212").Trim();
            if (isFirst ? group.Length is 0 or > 3 || (group[0] == '0' && !acceptLeadingZero) : group.Length != 3)
                return false;
            isFirst = false;
        }

        return true;
    }
}
