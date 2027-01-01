using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Styling;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// A window that draws its own title bar: an icon, the title, two slots for the application's own items,
/// and the minimize, maximize or restore, and close buttons.
/// </summary>
/// <remarks>
/// <para>
/// The title bar is the only fixed part: everything below it is the window's <see cref="ContentControl.Content"/>.
/// The theme asks the platform for a border without a title bar
/// (<see cref="WindowDecorations.BorderOnly"/>, client area extended), so the system draws none of its own.
/// </para>
/// <para>
/// The window moves when its title bar is dragged and maximizes, or restores, when it is double-clicked.
/// A control in one of the two slots that handles the press itself, such as a button, keeps it.
/// </para>
/// </remarks>
[TemplatePart(TitleBarPartName, typeof(Control))]
[TemplatePart(MinimizeButtonPartName, typeof(Button))]
[TemplatePart(MaximizeButtonPartName, typeof(Button))]
[TemplatePart(CloseButtonPartName, typeof(Button))]
[PseudoClasses(MaximizedPseudoClass)]
public class ShellWindow : Window
{
    /// <summary>The name of the template part that is dragged to move the window.</summary>
    private const string TitleBarPartName = "PART_TitleBar";

    /// <summary>The name of the template part that minimizes the window.</summary>
    private const string MinimizeButtonPartName = "PART_MinimizeButton";

    /// <summary>The name of the template part that maximizes or restores the window.</summary>
    private const string MaximizeButtonPartName = "PART_MaximizeButton";

    /// <summary>The name of the template part that closes the window.</summary>
    private const string CloseButtonPartName = "PART_CloseButton";

    /// <summary>The pseudo-class the window carries while it is maximized.</summary>
    private const string MaximizedPseudoClass = ":maximized";

    /// <summary>
    /// Defines the <see cref="TitleBarIcon"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> TitleBarIconProperty =
        AvaloniaProperty.Register<ShellWindow, object?>(nameof(TitleBarIcon));

    /// <summary>
    /// Defines the <see cref="IsTitleVisible"/> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsTitleVisibleProperty =
        AvaloniaProperty.Register<ShellWindow, bool>(nameof(IsTitleVisible), true);

    /// <summary>
    /// Defines the <see cref="TitleBarLeadingContent"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> TitleBarLeadingContentProperty =
        AvaloniaProperty.Register<ShellWindow, object?>(nameof(TitleBarLeadingContent));

    /// <summary>
    /// Defines the <see cref="TitleBarTrailingContent"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> TitleBarTrailingContentProperty =
        AvaloniaProperty.Register<ShellWindow, object?>(nameof(TitleBarTrailingContent));

    /// <summary>
    /// Defines the <see cref="TitleBarHeight"/> property.
    /// </summary>
    public static readonly StyledProperty<double> TitleBarHeightProperty =
        AvaloniaProperty.Register<ShellWindow, double>(nameof(TitleBarHeight), 40d);

    /// <summary>The part that is dragged to move the window.</summary>
    private Control? _titleBar;

    /// <summary>The button that minimizes the window.</summary>
    private Button? _minimizeButton;

    /// <summary>The button that maximizes or restores the window.</summary>
    private Button? _maximizeButton;

    /// <summary>The button that closes the window.</summary>
    private Button? _closeButton;

    /// <summary>
    /// Gets or sets what is drawn before the title: an <see cref="Image"/>, a <see cref="PathIcon"/>, or any
    /// other content. Nothing is drawn, and no room is taken, when it is <see langword="null"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="Window.Icon"/> is the icon the system shows in the task bar; it cannot be drawn in a window,
    /// which is why the title bar has its own.
    /// </remarks>
    public object? TitleBarIcon
    {
        get => GetValue(TitleBarIconProperty);
        set => SetValue(TitleBarIconProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether <see cref="Window.Title"/> is written in the title bar.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool IsTitleVisible
    {
        get => GetValue(IsTitleVisibleProperty);
        set => SetValue(IsTitleVisibleProperty, value);
    }

    /// <summary>
    /// Gets or sets the application's own items after the title, such as a search box or a few buttons. They
    /// take the room left between the title and <see cref="TitleBarTrailingContent"/>.
    /// </summary>
    public object? TitleBarLeadingContent
    {
        get => GetValue(TitleBarLeadingContentProperty);
        set => SetValue(TitleBarLeadingContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the application's own items before the window buttons, such as an account button.
    /// </summary>
    public object? TitleBarTrailingContent
    {
        get => GetValue(TitleBarTrailingContentProperty);
        set => SetValue(TitleBarTrailingContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the height of the title bar. Defaults to 40.
    /// </summary>
    public double TitleBarHeight
    {
        get => GetValue(TitleBarHeightProperty);
        set => SetValue(TitleBarHeightProperty, value);
    }

    /// <summary>
    /// Gets the key the theme is looked up with: <see cref="ShellWindow"/>, for this class and for every
    /// window an application derives from it.
    /// </summary>
    protected override Type StyleKeyOverride => typeof(ShellWindow);

    /// <summary>
    /// Finds the title bar and the three window buttons in the template and listens to them.
    /// </summary>
    /// <param name="e">The event data, which gives access to the template's named parts.</param>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        // A template can be applied more than once: without this, each button would act twice.
        if (_titleBar is not null) _titleBar.PointerPressed -= OnTitleBarPointerPressed;
        if (_minimizeButton is not null) _minimizeButton.Click -= OnMinimizeClick;
        if (_maximizeButton is not null) _maximizeButton.Click -= OnMaximizeClick;
        if (_closeButton is not null) _closeButton.Click -= OnCloseClick;

        _titleBar = e.NameScope.Find<Control>(TitleBarPartName);
        _minimizeButton = e.NameScope.Find<Button>(MinimizeButtonPartName);
        _maximizeButton = e.NameScope.Find<Button>(MaximizeButtonPartName);
        _closeButton = e.NameScope.Find<Button>(CloseButtonPartName);

        if (_titleBar is not null) _titleBar.PointerPressed += OnTitleBarPointerPressed;
        if (_minimizeButton is not null) _minimizeButton.Click += OnMinimizeClick;
        if (_maximizeButton is not null) _maximizeButton.Click += OnMaximizeClick;
        if (_closeButton is not null) _closeButton.Click += OnCloseClick;

        PseudoClasses.Set(MaximizedPseudoClass, WindowState == WindowState.Maximized);
        ApplyDrawnBorderTheme();
    }

    /// <summary>Keeps the <c>:maximized</c> pseudo-class in step with <see cref="Window.WindowState"/>.</summary>
    /// <param name="change">Details about the property that changed.</param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == WindowStateProperty)
            PseudoClasses.Set(MaximizedPseudoClass, WindowState == WindowState.Maximized);
    }

    /// <summary>
    /// Gives the border Avalonia draws itself, where the platform draws none (X11), the colour of this
    /// library's borders. The platform theme's own is a much brighter line.
    /// </summary>
    /// <remarks>
    /// The border is not part of the window's template: it belongs to <see cref="WindowDrawnDecorations"/>,
    /// themed through <see cref="Window.WindowDecorationsTheme"/>. The theme set here derives from the
    /// platform theme's and changes that one brush. It is set as a style would set it, so a theme the
    /// application gives the window wins; and nothing is set when the platform theme has none to derive from.
    /// </remarks>
    private void ApplyDrawnBorderTheme()
    {
        if (IsSet(WindowDecorationsThemeProperty)) return;
        if (!this.TryFindResource(typeof(WindowDrawnDecorations), ActualThemeVariant, out var found)) return;
        if (found is not ControlTheme platformTheme) return;

        // The selector needs its pseudo-class: the template sets the brush itself, and only a style that
        // depends on a state of the control takes precedence over a template's own value.
        Style border = new(x => x.Nesting().Class(":has-border").Template().OfType<Border>().Name("PART_WindowBorder"));
        border.Setters.Add(new Setter(Border.BorderBrushProperty, new DynamicResourceExtension("EnigmaBorderBrush")));

        ControlTheme theme = new(typeof(WindowDrawnDecorations)) { BasedOn = platformTheme };
        theme.Add(border);
        SetValue(WindowDecorationsThemeProperty, theme, BindingPriority.Style);
    }

    /// <summary>
    /// Maximizes the window, or restores it when it is maximized. Does nothing when the window cannot be
    /// maximized.
    /// </summary>
    private void ToggleMaximized()
    {
        if (!CanMaximize) return;

        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }

    /// <summary>
    /// Moves the window when its title bar is dragged with the left button, and maximizes or restores it on a
    /// double-click.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The title bar is not given the platform's title bar role: on X11 that role starts the move before the
    /// press reaches the application, so a double-click could never be told from a drag.
    /// </para>
    /// <para>
    /// Every second press of a run counts as a double-click, not only the second one: four quick clicks
    /// maximize and restore, as they do on a system title bar.
    /// </para>
    /// </remarks>
    /// <param name="sender">The title bar.</param>
    /// <param name="e">The event data.</param>
    private void OnTitleBarPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        if (WindowState == WindowState.FullScreen) return;

        if (e.ClickCount % 2 == 0)
            ToggleMaximized();
        else
            BeginMoveDrag(e);

        e.Handled = true;
    }

    /// <summary>Minimizes the window.</summary>
    /// <param name="sender">The minimize button.</param>
    /// <param name="e">The event data.</param>
    private void OnMinimizeClick(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    /// <summary>Maximizes or restores the window.</summary>
    /// <param name="sender">The maximize button.</param>
    /// <param name="e">The event data.</param>
    private void OnMaximizeClick(object? sender, RoutedEventArgs e) => ToggleMaximized();

    /// <summary>Closes the window, as the system's close button would: the closing can still be cancelled.</summary>
    /// <param name="sender">The close button.</param>
    /// <param name="e">The event data.</param>
    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}
