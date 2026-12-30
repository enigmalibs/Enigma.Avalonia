using System;

namespace Enigma.Avalonia.Desktop.Controls.Editors;

/// <summary>
/// A <see cref="ByteArrayEditor"/> that encodes and decodes byte arrays as padded Base64 strings.
/// Whitespace and line breaks in the text are ignored.
/// </summary>
public class Base64Editor : ByteArrayEditor
{
    /// <summary>
    /// Encodes <paramref name="value"/> as a Base64 string.
    /// </summary>
    /// <param name="value">The byte array to encode.</param>
    /// <returns>The Base64 string representation of <paramref name="value"/>.</returns>
    protected override string FormatValue(byte[] value)
        => Convert.ToBase64String(value);

    /// <summary>
    /// Attempts to decode <paramref name="text"/> from Base64 into a byte array.
    /// </summary>
    /// <param name="text">The Base64 string to decode.</param>
    /// <param name="result">The decoded byte array when the method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> if decoding succeeded; otherwise <see langword="false"/>.</returns>
    protected override bool TryParse(string? text, out byte[] result)
    {
        result = [];
        if (text is null) return true;

        // Four characters encode at most three bytes, so the text's own length is always enough.
        var buffer = new byte[text.Length];
        if (!Convert.TryFromBase64String(text, buffer, out var written)) return false;

        result = buffer[..written];
        return true;
    }
}
