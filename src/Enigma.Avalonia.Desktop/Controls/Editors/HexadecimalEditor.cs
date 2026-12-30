using System;
using System.Buffers;

namespace Enigma.Avalonia.Desktop.Controls.Editors;

/// <summary>
/// A <see cref="ByteArrayEditor"/> that encodes and decodes byte arrays as hexadecimal strings. It
/// writes lowercase digits and reads either case; whitespace and line breaks in the text are ignored.
/// </summary>
public class HexadecimalEditor : ByteArrayEditor
{
    /// <summary>
    /// Encodes <paramref name="value"/> as a hexadecimal string.
    /// </summary>
    /// <param name="value">The byte array to encode.</param>
    /// <returns>The hexadecimal string representation of <paramref name="value"/>.</returns>
    protected override string FormatValue(byte[] value)
        => Convert.ToHexStringLower(value);

    /// <summary>
    /// Attempts to decode <paramref name="text"/> from hexadecimal into a byte array.
    /// </summary>
    /// <param name="text">The hexadecimal string to decode.</param>
    /// <param name="result">The decoded byte array when the method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> if decoding succeeded; otherwise <see langword="false"/>.</returns>
    protected override bool TryParse(string? text, out byte[] result)
    {
        result = [];
        if (text is null) return true;

        // Unlike the Base64 decoder, Convert's hexadecimal one does not skip whitespace.
        var digits = new char[text.Length];
        var count = 0;
        foreach (var character in text)
        {
            if (character is not (' ' or '\t' or '\r' or '\n'))
                digits[count++] = character;
        }

        var decoded = new byte[count / 2];
        if (Convert.FromHexString(digits.AsSpan(0, count), decoded, out _, out _) != OperationStatus.Done)
            return false;

        result = decoded;
        return true;
    }
}
