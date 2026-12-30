using System.ComponentModel.DataAnnotations;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless.XUnit;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Avalonia.Desktop.Controls.Editors;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The two binary editors: they encode and decode their bytes, leave an untouched value alone, and show the
/// validation errors of the view model like every other typed editor.
/// </summary>
public sealed class ByteArrayEditorTests
{
    /// <summary>Creates one of the two editors.</summary>
    /// <param name="hex">Whether to create the hexadecimal one.</param>
    /// <returns>The editor.</returns>
    private static ByteArrayEditor Create(bool hex) => hex ? new HexadecimalEditor() : new Base64Editor();

    /// <summary>Gives the editor the focus and takes it away again, with an optional edit in between.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="text">The text to type, or <see langword="null"/> to type nothing.</param>
    private static void Visit(ByteArrayEditor editor, string? text = null)
    {
        Button next = new() { Content = "Next" };
        var window = ControlCatalog.Realise(new StackPanel { Children = { editor, next } });
        editor.Focus();
        if (text is not null)
            editor.Text = text;
        next.Focus();
        window.Close();
    }

    /// <summary>
    /// <see cref="Base64Editor"/> round-trips a byte array as padded Base64.
    /// </summary>
    [AvaloniaFact]
    public void Base64Editor_RoundTripsAByteArray()
    {
        byte[] payload = [0x01, 0x02, 0x03, 0xFA];
        Base64Editor encoding = new();

        encoding.Value = payload;

        Assert.Equal("AQID+g==", encoding.Text);

        Base64Editor decoding = new();
        decoding.Text = "AQID+g==";

        Assert.Equal(payload, decoding.Value);
        Assert.False(decoding.HasValidationError);
    }

    /// <summary>
    /// <see cref="HexadecimalEditor"/> round-trips a byte array. The encoder emits lower case; the
    /// decoder accepts either.
    /// </summary>
    [AvaloniaFact]
    public void HexadecimalEditor_RoundTripsAByteArray()
    {
        byte[] payload = [0x01, 0x02, 0x03, 0xFA];
        HexadecimalEditor encoding = new();

        encoding.Value = payload;

        Assert.Equal("010203fa", encoding.Text);

        HexadecimalEditor decoding = new();
        decoding.Text = "0A0B";

        Assert.Equal<byte[]>([0x0A, 0x0B], decoding.Value);
        Assert.False(decoding.HasValidationError);
    }

    /// <summary>Undecodable text raises the error and leaves the last good value in place.</summary>
    /// <param name="hex">Whether to exercise the hexadecimal editor rather than the Base64 one.</param>
    /// <param name="invalidText">Text the editor cannot decode.</param>
    [AvaloniaTheory]
    [InlineData(false, "!!!not base64!!!")]
    [InlineData(false, "-_-_")]     // base64url is a different alphabet
    [InlineData(false, "QU\u00e9D")] // outside ASCII
    [InlineData(false, "QUJ")]      // truncated
    [InlineData(false, "QU=")]      // incomplete padding
    [InlineData(false, "QUI=QUJD")] // data after the padding
    [InlineData(true, "ZZZZ")]
    [InlineData(true, "0x0a")]      // no prefix
    [InlineData(true, "0a-0b")]     // no separator but whitespace
    [InlineData(true, "abc")]       // odd number of digits
    [InlineData(true, "0\uff11")]   // a full-width digit is not a hexadecimal digit
    public void AByteArrayEditor_RejectsUndecodableTextWithoutLosingItsValue(bool hex, string invalidText)
    {
        byte[] payload = [0x01, 0x02, 0x03];
        ByteArrayEditor editor = hex ? new HexadecimalEditor() : new Base64Editor();
        editor.Value = payload;

        editor.Text = invalidText;

        Assert.True(editor.HasValidationError);
        Assert.Equal($"Invalid value '{invalidText}'", editor.ValidationErrorMessage);
        Assert.Equal(payload, editor.Value);
        Assert.Contains(":error", editor.Classes);
    }

    /// <summary>
    /// Pasted text is often wrapped or spaced out: both decoders ignore spaces, tabs and line breaks,
    /// wherever they are.
    /// </summary>
    /// <param name="hex">Whether to exercise the hexadecimal editor rather than the Base64 one.</param>
    /// <param name="text">The same three bytes, spread out.</param>
    [AvaloniaTheory]
    [InlineData(false, "QU JD")]
    [InlineData(false, " Q\tUJ\r\nD\n")]
    [InlineData(true, "41 42 43")]
    [InlineData(true, " 4\t142\r\n43\n")]
    public void AByteArrayEditor_IgnoresWhitespaceInTheText(bool hex, string text)
    {
        ByteArrayEditor editor = hex ? new HexadecimalEditor() : new Base64Editor();

        editor.Text = text;

        Assert.Equal<byte[]>([0x41, 0x42, 0x43], editor.Value);
        Assert.False(editor.HasValidationError);
    }

    /// <summary>Clearing a byte-array editor clears the value, with no error.</summary>
    [AvaloniaFact]
    public void ClearingAByteArrayEditor_ClearsItsValue()
    {
        Base64Editor editor = new();
        editor.Value = [1, 2, 3];

        editor.Text = string.Empty;

        Assert.Null(editor.Value);
        Assert.False(editor.HasValidationError);
    }

    /// <summary>
    /// Arrays are compared by reference, so a copy of the same bytes would reach the view model as a change
    /// the user never made.
    /// </summary>
    /// <param name="hex">Whether to exercise the hexadecimal editor.</param>
    /// <param name="bytes">The bytes to bind.</param>
    [AvaloniaTheory]
    [InlineData(true, new byte[] { 0x41, 0x42 })]
    [InlineData(false, new byte[] { 0x41, 0x42 })]
    [InlineData(true, new byte[0])]
    [InlineData(false, new byte[0])]
    public void FocusPassingThrough_LeavesTheBoundArrayAlone(bool hex, byte[] bytes)
    {
        var editor = Create(hex);
        editor.Value = bytes;
        var changes = 0;
        editor.PropertyChanged += (_, e) => changes += e.Property == ByteArrayEditor.ValueProperty ? 1 : 0;

        Visit(editor);

        Assert.Same(bytes, editor.Value);
        Assert.Equal(0, changes);
    }

    /// <summary>Edited text is rewritten in the editor's own encoding, without another change of the value.</summary>
    /// <param name="hex">Whether to exercise the hexadecimal editor.</param>
    /// <param name="typed">The typed text.</param>
    /// <param name="normalised">The text expected once the focus has left.</param>
    [AvaloniaTheory]
    [InlineData(true, "41 4A", "414a")]
    [InlineData(false, "QU\nI=", "QUI=")]
    public void LeavingAnEditedEditor_NormalisesItsText(bool hex, string typed, string normalised)
    {
        var editor = Create(hex);
        var changes = 0;
        editor.PropertyChanged += (_, e) => changes += e.Property == ByteArrayEditor.ValueProperty ? 1 : 0;

        Visit(editor, typed);

        Assert.Equal(normalised, editor.Text);
        Assert.Equal(1, changes);
    }

    /// <summary>Text that cannot be decoded keeps its message, naming it, once the focus has left.</summary>
    /// <param name="hex">Whether to exercise the hexadecimal editor.</param>
    [AvaloniaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void LeavingUndecodableText_KeepsItsMessage(bool hex)
    {
        var editor = Create(hex);

        Visit(editor, "?!");

        Assert.Equal("?!", editor.Text);
        Assert.Equal("Invalid value '?!'", editor.ValidationErrorMessage);
    }

    /// <summary>The view model's own validation error shows in the editor, and goes away with its cause.</summary>
    /// <param name="hex">Whether to exercise the hexadecimal editor.</param>
    /// <param name="tooLong">The text of three bytes.</param>
    /// <param name="valid">The text of two bytes.</param>
    [AvaloniaTheory]
    [InlineData(true, "414243", "4142")]
    [InlineData(false, "QUJD", "QUI=")]
    public void AValidationErrorOfTheViewModel_ShowsInTheEditor(bool hex, string tooLong, string valid)
    {
        PayloadViewModel viewModel = new();
        var editor = Create(hex);
        editor.Bind(ByteArrayEditor.ValueProperty, new Binding(nameof(PayloadViewModel.Payload)) { Source = viewModel });

        editor.Text = tooLong;
        Assert.True(editor.HasValidationError);
        Assert.Equal("Two bytes at most", editor.ValidationErrorMessage);

        editor.Text = valid;
        Assert.False(editor.HasValidationError);
        Assert.Equal<byte>([0x41, 0x42], viewModel.Payload ?? []);
    }
}

/// <summary>A view model with a validated payload.</summary>
internal sealed class PayloadViewModel : ObservableValidator
{
    /// <summary>Gets or sets the payload, of two bytes at most.</summary>
    [MaxLength(2, ErrorMessage = "Two bytes at most")]
    public byte[]? Payload { get; set => SetProperty(ref field, value, validate: true); }
}
