using System;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Editors;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// Each typed editor formats and parses its own type, and rejects text it cannot parse without
/// losing the value it already holds.
/// </summary>
/// <remarks>
/// Every editor is a <see cref="TextBox"/>, so these run headless; the value/text synchronisation
/// itself lives in static property-changed handlers and needs no template, which is why most cases
/// skip the window. The two that assert the <c>:error</c> state reaching the template do realise one.
/// </remarks>
public sealed class EditorRoundTripTests
{
    /// <summary>
    /// Asserts the three claims that define a typed editor: value formats to text, text parses back
    /// to the value, and unparseable text raises <c>:error</c> while leaving the value alone.
    /// </summary>
    /// <typeparam name="TEditor">The editor under test.</typeparam>
    /// <typeparam name="T">The value type it edits.</typeparam>
    /// <param name="value">A representative value.</param>
    /// <param name="text">The text that value formats to, invariant-culture.</param>
    /// <param name="invalidText">Text the editor cannot parse.</param>
    private static void AssertRoundTrip<TEditor, T>(T value, string text, string invalidText)
        where TEditor : BaseEditor<T>, new()
        where T : struct
    {
        TEditor formatting = new();
        formatting.Value = value;
        Assert.Equal(text, formatting.Text);
        Assert.False(formatting.HasValidationError);

        TEditor parsing = new();
        parsing.Text = text;
        Assert.Equal(value, parsing.Value);
        Assert.False(parsing.HasValidationError);

        TEditor rejecting = new();
        rejecting.Value = value;
        rejecting.Text = invalidText;
        Assert.True(rejecting.HasValidationError);
        Assert.Equal($"Invalid value '{invalidText}'", rejecting.ValidationErrorMessage);
        Assert.Equal(value, rejecting.Value);
        Assert.Contains(":error", rejecting.Classes);
    }

    [AvaloniaFact]
    public void IntEditor_RoundTripsItsValue() => AssertRoundTrip<IntEditor, int>(-42, "-42", "abc");

    [AvaloniaFact]
    public void UIntEditor_RoundTripsItsValue() => AssertRoundTrip<UIntEditor, uint>(4_000_000_000, "4000000000", "-1");

    [AvaloniaFact]
    public void LongEditor_RoundTripsItsValue() => AssertRoundTrip<LongEditor, long>(long.MinValue, "-9223372036854775808", "9223372036854775808");

    [AvaloniaFact]
    public void ULongEditor_RoundTripsItsValue() => AssertRoundTrip<ULongEditor, ulong>(ulong.MaxValue, "18446744073709551615", "-1");

    [AvaloniaFact]
    public void ShortEditor_RoundTripsItsValue() => AssertRoundTrip<ShortEditor, short>(-32_768, "-32768", "32768");

    [AvaloniaFact]
    public void UShortEditor_RoundTripsItsValue() => AssertRoundTrip<UShortEditor, ushort>(65_535, "65535", "65536");

    [AvaloniaFact]
    public void DoubleEditor_RoundTripsItsValue() => AssertRoundTrip<DoubleEditor, double>(-1.5, "-1.5", "1,5");

    [AvaloniaFact]
    public void SingleEditor_RoundTripsItsValue() => AssertRoundTrip<SingleEditor, float>(0.25f, "0.25", "nope");

    [AvaloniaFact]
    public void DecimalEditor_RoundTripsItsValue() => AssertRoundTrip<DecimalEditor, decimal>(19.99m, "19.99", "abc");

    /// <summary>
    /// <see cref="DecimalEditor"/> accepts group separators without being told to by its format string.
    /// Pinned because the sibling editors do not.
    /// </summary>
    /// <param name="text">A number written with group separators.</param>
    /// <param name="expected">The number, without them.</param>
    [AvaloniaTheory]
    [InlineData("1,999.99", "1999.99")]
    [InlineData("-1,234,567", "-1234567")]
    [InlineData(" 12,345 ", "12345")]
    [InlineData("1,234-", "-1234")]
    public void DecimalEditor_AcceptsInvariantGroupSeparators(string text, string expected)
    {
        DecimalEditor editor = new();

        editor.Text = text;

        Assert.False(editor.HasValidationError);
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), editor.Value);
    }

    /// <summary>
    /// A comma that does not group three digits is a decimal comma or a slip of the finger. .NET would drop
    /// it and store another number, so the editor refuses the text.
    /// </summary>
    /// <param name="text">Text whose comma groups anything but three digits.</param>
    [AvaloniaTheory]
    [InlineData("1,5")]
    [InlineData("3,14")]
    [InlineData("0,500")]
    [InlineData("1,2,3")]
    [InlineData("12,34.5")]
    [InlineData("1234,567")]
    [InlineData("1,,234")]
    [InlineData(",500")]
    [InlineData("1.234,56")]
    public void DecimalEditor_RefusesACommaThatDoesNotGroupThreeDigits(string text)
    {
        DecimalEditor editor = new() { Value = 7m };

        editor.Text = text;

        Assert.True(editor.HasValidationError);
        Assert.Equal(7m, editor.Value);
    }

    /// <summary>
    /// The separators the editor wrote are only decoration: adding or deleting a digit moves the others
    /// around them, and the text is still the number the user sees.
    /// </summary>
    /// <param name="edited">The text after one edit of <c>1,234.50</c>.</param>
    /// <param name="expected">The number it stands for.</param>
    [AvaloniaTheory]
    [InlineData("1,2345.50", "12345.50")]
    [InlineData("1,23.50", "123.50")]
    [InlineData(",234.50", "234.50")]
    [InlineData("1,234.5", "1234.5")]
    public void EditingAroundTheEditorsOwnSeparators_KeepsTheTextValid(string edited, string expected)
    {
        DecimalEditor editor = new() { FormatString = "N2", Value = 1234.5m };
        Assert.Equal("1,234.50", editor.Text);

        editor.Text = edited;

        Assert.False(editor.HasValidationError);
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), editor.Value);
    }

    /// <summary>Replacing the whole text of a formatted editor is typing, even though the old text held a comma.</summary>
    [AvaloniaFact]
    public void TypingADecimalCommaOverAFormattedValue_IsRefused()
    {
        DecimalEditor editor = new() { FormatString = "N2", Value = 1234.5m };

        editor.Text = "1";
        editor.Text = "1,";
        editor.Text = "1,5";

        Assert.True(editor.HasValidationError);
        Assert.Equal(1m, editor.Value);
    }

    /// <summary>Asserts that an editor reads its own formatted text, and that text after a digit was added.</summary>
    /// <typeparam name="TEditor">The editor under test.</typeparam>
    /// <typeparam name="T">The value type it edits.</typeparam>
    /// <param name="format">The format string.</param>
    /// <param name="value">The value to render.</param>
    /// <param name="text">The text it renders as.</param>
    /// <param name="edited">The same text after one more digit.</param>
    /// <param name="editedValue">The value of the edited text.</param>
    private static void AssertReadsItsOwnFormat<TEditor, T>(string format, T value, string text, string edited, T editedValue)
        where TEditor : BaseEditor<T>, new()
        where T : struct
    {
        TEditor editing = new() { FormatString = format, Value = value };
        Assert.Equal(text, editing.Text);
        editing.Text = edited;
        Assert.False(editing.HasValidationError);
        Assert.Equal(editedValue, editing.Value);

        // Pasted, the separators are not the editor's own, but they are where the format puts them.
        TEditor pasting = new() { FormatString = format };
        pasting.Text = text;
        Assert.False(pasting.HasValidationError);
        Assert.Equal(value, pasting.Value);
    }

    /// <summary>Every numeric editor reads the text its own format string wrote.</summary>
    [AvaloniaFact]
    public void EveryNumericEditor_ReadsItsOwnFormat()
    {
        AssertReadsItsOwnFormat<DoubleEditor, double>("N2", 1234.5, "1,234.50", "1,2345.50", 12345.5);
        AssertReadsItsOwnFormat<SingleEditor, float>("N1", -1234.5f, "-1,234.5", "-1,2349.5", -12349.5f);
        AssertReadsItsOwnFormat<DecimalEditor, decimal>("#,##0.00", 1234.5m, "1,234.50", "1,2345.50", 12345.5m);
        AssertReadsItsOwnFormat<IntEditor, int>("N0", -12_345, "-12,345", "-12,3456", -123_456);
        AssertReadsItsOwnFormat<IntEditor, int>("N", 1234, "1,234.00", "1,2345.00", 12_345);
        AssertReadsItsOwnFormat<LongEditor, long>("#,##0", 9_876_543_210, "9,876,543,210", "9,876,543,2101", 98_765_432_101);
        AssertReadsItsOwnFormat<ShortEditor, short>("N0", 1234, "1,234", "1,2345", 12_345);
        AssertReadsItsOwnFormat<UIntEditor, uint>("N0", 1234, "1,234", "1,2345", 12_345);
        AssertReadsItsOwnFormat<ULongEditor, ulong>("N0", 1234, "1,234", "1,2345", 12_345);
        AssertReadsItsOwnFormat<UShortEditor, ushort>("N0", 1234, "1,234", "1,2345", 12_345);
    }

    /// <summary>
    /// Group separators are accepted only where the format writes them, and only where they group three
    /// digits: anywhere else a comma may be a decimal one.
    /// </summary>
    /// <param name="format">The format string.</param>
    /// <param name="text">The typed text.</param>
    [AvaloniaTheory]
    [InlineData(null, "1,234")]
    [InlineData("F2", "1,234")]
    [InlineData("N2", "1,5")]
    [InlineData("N2", "0,500")]
    public void ACommaTheFormatDoesNotWrite_IsRefused(string? format, string text)
    {
        DoubleEditor editor = new() { FormatString = format };

        editor.Text = text;

        Assert.True(editor.HasValidationError);
        Assert.Null(editor.Value);
    }

    /// <summary>An integer editor reads back the zeros its format appends, but still refuses a fraction.</summary>
    /// <param name="format">The format string.</param>
    /// <param name="text">The typed text.</param>
    /// <param name="isValid">Whether the editor accepts it.</param>
    [AvaloniaTheory]
    [InlineData("F2", "12.00", true)]
    [InlineData("F2", "12.50", false)]
    [InlineData(null, "12.00", false)]
    [InlineData("N0", "1.000", false)]
    public void AnIntegerEditor_ReadsBackOnlyTheDecimalsItsFormatWrites(string? format, string text, bool isValid)
    {
        IntEditor editor = new() { FormatString = format };

        editor.Text = text;

        Assert.Equal(!isValid, editor.HasValidationError);
        Assert.Equal(isValid ? 12 : null, editor.Value);
    }

    /// <summary>A format that pads with zeros writes a leading zero group, which has to parse back.</summary>
    [AvaloniaFact]
    public void AZeroPaddedFormat_ParsesBack()
    {
        DecimalEditor editor = new() { FormatString = "0,000" };

        editor.Text = "0,042";

        Assert.False(editor.HasValidationError);
        Assert.Equal(42m, editor.Value);
    }

    /// <summary>
    /// Parsing is invariant-culture, deliberately: a comma decimal separator is rejected rather than
    /// silently reinterpreted, so a value never changes magnitude because of the machine's locale.
    /// </summary>
    [AvaloniaFact]
    public void ADecimalCommaSeparator_IsRejectedRatherThanReinterpreted()
    {
        DoubleEditor editor = new();

        editor.Text = "1,5";

        Assert.True(editor.HasValidationError);
        Assert.Null(editor.Value);
    }

    /// <summary>
    /// .NET parses these, and turns a number too large for the type into an infinity. They pass range checks
    /// written with comparisons, so the editor refuses them.
    /// </summary>
    /// <param name="text">Text that gives no finite number.</param>
    [AvaloniaTheory]
    [InlineData("NaN")]
    [InlineData("nan")]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    [InlineData("\u221e")]
    [InlineData("1e999")]
    [InlineData("-1e999")]
    public void TextThatGivesNoFiniteNumber_IsRefused(string text)
    {
        DoubleEditor wide = new() { Value = 7 };
        SingleEditor narrow = new() { Value = 7 };

        wide.Text = text;
        narrow.Text = text;

        Assert.True(wide.HasValidationError);
        Assert.Equal(7, wide.Value);
        Assert.True(narrow.HasValidationError);
        Assert.Equal(7, narrow.Value);
    }

    /// <summary>The limit is the one of the editor's own type: 1e39 is too large for a float only.</summary>
    [AvaloniaFact]
    public void ANumberTooLargeForAFloat_IsStillADouble()
    {
        SingleEditor narrow = new() { Text = "1e39" };
        DoubleEditor wide = new() { Text = "1e39" };

        Assert.True(narrow.HasValidationError);
        Assert.Null(narrow.Value);
        Assert.False(wide.HasValidationError);
        Assert.Equal(1e39, wide.Value);
    }

    /// <summary>A result the application computed is shown as it is, and is no error of the user.</summary>
    [AvaloniaFact]
    public void ANonFiniteValueFromTheApplication_IsShown()
    {
        DoubleEditor editor = new() { Value = double.NaN };
        Assert.Equal("NaN", editor.Text);
        Assert.False(editor.HasValidationError);

        editor.Value = double.NegativeInfinity;
        Assert.Equal("-Infinity", editor.Text);
        Assert.Equal(double.NegativeInfinity, editor.Value);
        Assert.False(editor.HasValidationError);
    }

    /// <summary>The format string is applied when formatting, and the formatted text still parses back.</summary>
    [AvaloniaFact]
    public void TheFormatString_IsAppliedWhenFormatting()
    {
        DoubleEditor editor = new() { FormatString = "F2" };

        editor.Value = 1.5;

        Assert.Equal("1.50", editor.Text);
        Assert.Equal(1.5, editor.Value);
    }

    /// <summary>An editor an application derives needs only a parser; the culture and the format string are handled.</summary>
    [AvaloniaFact]
    public void ADerivedEditor_InheritsTheFormatting()
    {
        TimeSpanEditor editor = new() { Value = new TimeSpan(1, 2, 3) };
        Assert.Equal("01:02:03", editor.Text);

        TimeSpanEditor formatted = new() { FormatString = @"h\:mm", Value = new TimeSpan(1, 2, 3) };
        Assert.Equal("1:02", formatted.Text);
    }

    /// <summary>A derived editor that formats its values itself, as every one had to before, still does.</summary>
    [AvaloniaFact]
    public void ADerivedEditorsOwnFormatting_Wins()
    {
        MinutesEditor editor = new() { Value = TimeSpan.FromMinutes(90) };

        Assert.Equal("90 min", editor.Text);
    }

    /// <summary>The custom editor of the guide.</summary>
    private class TimeSpanEditor : BaseEditor<TimeSpan>
    {
        /// <inheritdoc />
        protected override bool TryParse(string? text, out TimeSpan result)
            => TimeSpan.TryParse(text, CultureInfo.InvariantCulture, out result);
    }

    /// <summary>An editor with its own notation.</summary>
    private sealed class MinutesEditor : TimeSpanEditor
    {
        /// <inheritdoc />
        protected override string FormatValue(TimeSpan value)
            => string.Create(CultureInfo.InvariantCulture, $"{value.TotalMinutes} min");
    }

    /// <summary>Clearing the text yields <c>default(T)</c> unless the editor opts into null.</summary>
    [AvaloniaFact]
    public void ClearingTheText_YieldsDefaultUnlessNullWhenEmptyIsSet()
    {
        IntEditor defaulting = new();
        defaulting.Value = 7;
        defaulting.Text = string.Empty;
        Assert.Equal(0, defaulting.Value);
        Assert.False(defaulting.HasValidationError);

        IntEditor nulling = new() { NullWhenEmpty = true };
        nulling.Value = 7;
        nulling.Text = string.Empty;
        Assert.Null(nulling.Value);
        Assert.False(nulling.HasValidationError);
    }

    /// <summary>Correcting invalid text clears the error and updates the value.</summary>
    [AvaloniaFact]
    public void CorrectingInvalidText_ClearsTheError()
    {
        IntEditor editor = new();
        editor.Text = "abc";
        Assert.True(editor.HasValidationError);

        editor.Text = "12";

        Assert.False(editor.HasValidationError);
        Assert.Null(editor.ValidationErrorMessage);
        Assert.Equal(12, editor.Value);
        Assert.DoesNotContain(":error", editor.Classes);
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
    /// The end-to-end claim: <c>:error</c> is not just a flag, it reaches the template — the error
    /// message becomes visible and the input border picks up the error brush.
    /// </summary>
    [AvaloniaFact]
    public void TheErrorState_ReachesTheTemplate()
    {
        IntEditor editor = new() { Title = "Amount" };
        var window = ControlCatalog.Realise(editor);
        var message = Part(editor, "PART_ErrorMessage");
        var border = (Border)Part(editor, "PART_Border");
        Assert.False(message.IsVisible);

        editor.Text = "abc";
        Dispatcher.UIThread.RunJobs();

        Assert.True(message.IsVisible);
        Application.Current!.TryFindResource("EnigmaErrorBrush", ThemeVariant.Dark, out var errorBrush);
        Assert.Same(errorBrush, border.BorderBrush);
        window.Close();
    }

    /// <summary>The message the template renders is the editor's own validation message.</summary>
    [AvaloniaFact]
    public void TheTemplateRendersTheValidationMessage()
    {
        IntEditor editor = new();
        var window = ControlCatalog.Realise(editor);

        editor.Text = "abc";
        Dispatcher.UIThread.RunJobs();

        var message = (TextBlock)Part(editor, "PART_ErrorMessage");
        Assert.Equal("Invalid value 'abc'", message.Text);
        window.Close();
    }

    /// <summary>Finds a named element of a control's own template.</summary>
    /// <param name="control">The templated control.</param>
    /// <param name="name">The part name.</param>
    /// <returns>The part.</returns>
    private static Control Part(Control control, string name) => control
        .GetVisualDescendants()
        .OfType<Control>()
        .Single(child => ReferenceEquals(child.TemplatedParent, control) && child.Name == name);
}
