using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Editors;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Controls;

/// <summary>
/// The frame of an editor is thin until the editor has the focus, and growing it moves nothing. Both editor
/// templates are covered: they write their frame each on their own.
/// </summary>
public sealed class EditorFrameTests
{
    /// <summary>Gets a named element of an editor's own template.</summary>
    /// <typeparam name="T">The element's type.</typeparam>
    /// <param name="editor">The editor.</param>
    /// <param name="name">The part's name.</param>
    /// <returns>The element.</returns>
    private static T Part<T>(BaseEditor editor, string name) where T : Control => editor.GetVisualDescendants()
        .OfType<T>()
        .Single(child => ReferenceEquals(child.TemplatedParent, editor) && child.Name == name);

    /// <summary>Lets an editor react to a change, and lays it out.</summary>
    /// <param name="window">The editor's window.</param>
    private static void Settle(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
    }

    /// <summary>Checks how thick an editor's frame is, and which brush draws it.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="thickness">The expected thickness, the same on the four sides.</param>
    /// <param name="brushKey">The theme key of the expected brush.</param>
    private static void AssertFrame(BaseEditor editor, double thickness, string brushKey)
    {
        var frame = Part<Border>(editor, "PART_Border");
        Assert.True(TestApp.Running.TryFindResource(brushKey, ThemeVariant.Dark, out var brush));

        Assert.Equal(new Thickness(thickness), frame.BorderThickness);
        Assert.Same(brush, frame.BorderBrush);
    }

    /// <summary>Creates an editor with every slot of its template filled.</summary>
    /// <param name="type">The editor's type.</param>
    /// <returns>The editor.</returns>
    private static BaseEditor Create(Type type)
    {
        var editor = Assert.IsAssignableFrom<BaseEditor>(Activator.CreateInstance(type));
        editor.Title = "Width";
        editor.Text = "1280";
        editor.Unit = "px";
        editor.LeadingContent = new TextBlock { Text = "↔" };
        editor.ActionContent = new Button { Content = "Go" };
        return editor;
    }

    /// <summary>The frame is 1 px at rest and under the pointer, and 2 px while the editor has the focus.</summary>
    /// <param name="type">The editor's type.</param>
    [AvaloniaTheory]
    [InlineData(typeof(TextEditor))]
    [InlineData(typeof(MultiLineTextEditor))]
    public void TheFrame_IsThinUntilTheEditorHasTheFocus(Type type)
    {
        var editor = Create(type);
        TextEditor other = new();
        var window = ControlCatalog.Realise(new StackPanel { Children = { editor, other } });

        AssertFrame(editor, 1, "EnigmaBorderBrush");

        var frame = Part<Border>(editor, "PART_Border");
        var middle = frame.TranslatePoint(new Point(frame.Bounds.Width / 2, frame.Bounds.Height / 2), window);
        Assert.NotNull(middle);
        window.MouseMove(middle.Value);
        Settle(window);
        Assert.True(editor.IsPointerOver);
        AssertFrame(editor, 1, "EnigmaForegroundTertiaryBrush");

        editor.Focus();
        Settle(window);
        AssertFrame(editor, 2, "EnigmaAccentBrush");

        window.MouseMove(new Point(window.Width - 1, window.Height - 1));
        other.Focus();
        Settle(window);
        AssertFrame(editor, 1, "EnigmaBorderBrush");
        window.Close();
    }

    /// <summary>The focus on the action button is the editor's too.</summary>
    /// <param name="type">The editor's type.</param>
    [AvaloniaTheory]
    [InlineData(typeof(TextEditor))]
    [InlineData(typeof(MultiLineTextEditor))]
    public void TheFrame_IsThickWhileTheActionContentHasTheFocus(Type type)
    {
        var editor = Create(type);
        var window = ControlCatalog.Realise(editor);

        Assert.IsType<Button>(editor.ActionContent).Focus();
        Settle(window);

        AssertFrame(editor, 2, "EnigmaAccentBrush");
        window.Close();
    }

    /// <summary>An error changes the colour of the frame, not its thickness.</summary>
    /// <param name="type">The editor's type.</param>
    [AvaloniaTheory]
    [InlineData(typeof(TextEditor))]
    [InlineData(typeof(MultiLineTextEditor))]
    public void AnError_KeepsTheThicknessOfTheFrame(Type type)
    {
        var editor = Create(type);
        var window = ControlCatalog.Realise(editor);

        editor.HasValidationError = true;
        Settle(window);
        AssertFrame(editor, 1, "EnigmaErrorBrush");

        editor.Focus();
        Settle(window);
        AssertFrame(editor, 2, "EnigmaErrorBrush");
        window.Close();
    }

    /// <summary>Taking the focus moves neither the editor nor anything inside its frame.</summary>
    /// <param name="type">The editor's type.</param>
    [AvaloniaTheory]
    [InlineData(typeof(TextEditor))]
    [InlineData(typeof(MultiLineTextEditor))]
    public void TakingTheFocus_MovesNothing(Type type)
    {
        string[] parts = ["PART_Title", "PART_LeadingContent", "PART_TextPresenter", "PART_UnitLabel", "PART_ActionContent"];
        var editor = Create(type);
        var window = ControlCatalog.Realise(editor);
        var before = Measure();

        editor.Focus();
        Settle(window);

        Assert.Equal(2d, Part<Border>(editor, "PART_Border").BorderThickness.Left);
        Assert.Equal(before, Measure());
        window.Close();

        Rect[] Measure() => [editor.Bounds, .. parts.Select(name => Area(Part<Control>(editor, name)))];

        Rect Area(Control part)
        {
            var origin = part.TranslatePoint(default, window);
            Assert.NotNull(origin);
            return new Rect(origin.Value, part.Bounds.Size);
        }
    }
}
