using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

// Inside Enigma.Avalonia.Desktop.Controls.*, the names ContentDialog and InfoBar are the namespaces of
// those controls before they are the controls: the aliases are how this file reaches the types.
using ContentDialogControl = Enigma.Avalonia.Desktop.Controls.ContentDialog.ContentDialog;
using InfoBarControl = Enigma.Avalonia.Desktop.Controls.InfoBar.InfoBar;

namespace Enigma.Avalonia.Desktop.Controls.Shell;

/// <summary>
/// A window that draws its own title bar and offers the regions an application is usually built from: a
/// menu bar, a navigation bar, a status bar and a right panel, all optional, around the window's content.
/// </summary>
/// <remarks>
/// <para>
/// The title bar is the only fixed part: an icon, the title, two slots for the application's own items,
/// and the minimize, maximize or restore, and close buttons. The theme asks the platform for a border
/// without a title bar (<see cref="WindowDecorations.BorderOnly"/>, client area extended), so the system
/// draws none of its own. A region that is not set takes no room, and a window that sets none is a title
/// bar above its <see cref="ContentControl.Content"/>.
/// </para>
/// <para>
/// The window moves when its title bar is dragged and maximizes, or restores, when it is double-clicked.
/// A press on something in the title bar that can take the keyboard focus — a button, a menu item, a text
/// box, a combo box — is that control's own, and so is a press in a popup opened from the title bar. An
/// element that cannot take the focus and still has to keep its presses is marked with the platform's
/// <c>WindowDecorationProperties.ElementRole="User"</c>.
/// </para>
/// <para>
/// Where Avalonia draws the window's frame itself, because the platform draws none (X11), the frame and
/// the window's content have rounded corners, of <see cref="TemplatedControl.CornerRadius"/>, as long as
/// the window is neither maximized nor in full screen. Where the system draws the frame, the corners are
/// the system's.
/// </para>
/// <para>
/// The window owns the three host controls the dialog, overlay and info bar services need
/// (<see cref="DialogHost"/>, <see cref="OverlayHost"/>, <see cref="InfoBarHost"/>) and shows them over
/// everything below the title bar. While a dialog or an overlay is open, the application's items in the
/// title bar are disabled; the window can still be moved, minimized, maximized and closed.
/// </para>
/// </remarks>
[TemplatePart(FramePartName, typeof(Border))]
[TemplatePart(TitleBarPartName, typeof(Control))]
[TemplatePart(MinimizeButtonPartName, typeof(Button))]
[TemplatePart(MaximizeButtonPartName, typeof(Button))]
[TemplatePart(CloseButtonPartName, typeof(Button))]
[TemplatePart(TitleBarMenuPartName, typeof(ContentPresenter))]
[TemplatePart(MenuBarPartName, typeof(ContentPresenter))]
[TemplatePart(RightPanelToggleButtonPartName, typeof(Button))]
[TemplatePart(RightPanelCloseButtonPartName, typeof(Button))]
[TemplatePart(ShellHostLayer.DialogPartName, typeof(ContentPresenter))]
[TemplatePart(ShellHostLayer.OverlayPartName, typeof(ContentPresenter))]
[TemplatePart(ShellHostLayer.InfoBarPartName, typeof(ContentPresenter))]
[PseudoClasses(MaximizedPseudoClass, ModalPseudoClass, MenuBelowPseudoClass, MenuInTitleBarPseudoClass, RightPanelPseudoClass, RightPanelOpenPseudoClass)]
public class ShellWindow : Window
{
    /// <summary>The name of the template part that holds everything, and clips it to the window's corners.</summary>
    private const string FramePartName = "PART_Frame";

    /// <summary>The name of the template part that is dragged to move the window.</summary>
    private const string TitleBarPartName = "PART_TitleBar";

    /// <summary>The name of the template part that minimizes the window.</summary>
    private const string MinimizeButtonPartName = "PART_MinimizeButton";

    /// <summary>The name of the template part that maximizes or restores the window.</summary>
    private const string MaximizeButtonPartName = "PART_MaximizeButton";

    /// <summary>The name of the template part that closes the window.</summary>
    private const string CloseButtonPartName = "PART_CloseButton";

    /// <summary>The name of the template part that shows the menu bar in the title bar.</summary>
    private const string TitleBarMenuPartName = "PART_TitleBarMenu";

    /// <summary>The name of the template part that shows the menu bar below the title bar.</summary>
    private const string MenuBarPartName = "PART_MenuBar";

    /// <summary>The name of the template part, in the title bar, that opens and closes the right panel.</summary>
    private const string RightPanelToggleButtonPartName = "PART_RightPanelToggleButton";

    /// <summary>The name of the template part, in the right panel, that closes it.</summary>
    private const string RightPanelCloseButtonPartName = "PART_RightPanelCloseButton";

    /// <summary>The pseudo-class the window carries while it is maximized.</summary>
    private const string MaximizedPseudoClass = ":maximized";

    /// <summary>The pseudo-class the window carries while a dialog or an overlay is open.</summary>
    private const string ModalPseudoClass = ":modal";

    /// <summary>The pseudo-class the window carries while it has a menu bar below its title bar.</summary>
    private const string MenuBelowPseudoClass = ":menu-below";

    /// <summary>The pseudo-class the window carries while it has a menu bar in its title bar.</summary>
    private const string MenuInTitleBarPseudoClass = ":menu-in-title-bar";

    /// <summary>The pseudo-class the window carries while it has a right panel, open or not.</summary>
    private const string RightPanelPseudoClass = ":right-panel";

    /// <summary>The pseudo-class the window carries while its right panel is open.</summary>
    private const string RightPanelOpenPseudoClass = ":right-panel-open";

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
        AvaloniaProperty.Register<ShellWindow, double>(nameof(TitleBarHeight), 44d);

    /// <summary>
    /// Defines the <see cref="MenuBar"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> MenuBarProperty =
        AvaloniaProperty.Register<ShellWindow, object?>(nameof(MenuBar));

    /// <summary>
    /// Defines the <see cref="MenuBarPlacement"/> property.
    /// </summary>
    public static readonly StyledProperty<ShellMenuBarPlacement> MenuBarPlacementProperty =
        AvaloniaProperty.Register<ShellWindow, ShellMenuBarPlacement>(nameof(MenuBarPlacement), ShellMenuBarPlacement.BelowTitleBar);

    /// <summary>
    /// Defines the <see cref="NavigationBar"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> NavigationBarProperty =
        AvaloniaProperty.Register<ShellWindow, object?>(nameof(NavigationBar));

    /// <summary>
    /// Defines the <see cref="NavigationBarPlacement"/> property.
    /// </summary>
    public static readonly StyledProperty<Dock> NavigationBarPlacementProperty =
        AvaloniaProperty.Register<ShellWindow, Dock>(nameof(NavigationBarPlacement), Dock.Left);

    /// <summary>
    /// Defines the <see cref="StatusBar"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> StatusBarProperty =
        AvaloniaProperty.Register<ShellWindow, object?>(nameof(StatusBar));

    /// <summary>
    /// Defines the <see cref="RightPanel"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> RightPanelProperty =
        AvaloniaProperty.Register<ShellWindow, object?>(nameof(RightPanel));

    /// <summary>
    /// Defines the <see cref="RightPanelTitle"/> property.
    /// </summary>
    public static readonly StyledProperty<string?> RightPanelTitleProperty =
        AvaloniaProperty.Register<ShellWindow, string?>(nameof(RightPanelTitle));

    /// <summary>
    /// Defines the <see cref="RightPanelWidth"/> property.
    /// </summary>
    public static readonly StyledProperty<double> RightPanelWidthProperty =
        AvaloniaProperty.Register<ShellWindow, double>(nameof(RightPanelWidth), 320d);

    /// <summary>
    /// Defines the <see cref="IsRightPanelOpen"/> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsRightPanelOpenProperty =
        AvaloniaProperty.Register<ShellWindow, bool>(nameof(IsRightPanelOpen), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// Defines the <see cref="IsRightPanelToggleVisible"/> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsRightPanelToggleVisibleProperty =
        AvaloniaProperty.Register<ShellWindow, bool>(nameof(IsRightPanelToggleVisible), true);

    /// <summary>The part that holds everything, and clips it to the window's corners.</summary>
    private Border? _frame;

    /// <summary>What Avalonia draws itself around the window, where the platform draws none of it.</summary>
    private WindowDrawnDecorations? _drawnDecorations;

    /// <summary>The part that is dragged to move the window.</summary>
    private Control? _titleBar;

    /// <summary>The button that minimizes the window.</summary>
    private Button? _minimizeButton;

    /// <summary>The button that maximizes or restores the window.</summary>
    private Button? _maximizeButton;

    /// <summary>The button that closes the window.</summary>
    private Button? _closeButton;

    /// <summary>The button, in the title bar, that opens and closes the right panel.</summary>
    private Button? _rightPanelToggleButton;

    /// <summary>The button, in the right panel, that closes it.</summary>
    private Button? _rightPanelCloseButton;

    /// <summary>The place of the menu bar in the title bar.</summary>
    private ContentPresenter? _titleBarMenuPresenter;

    /// <summary>The place of the menu bar below the title bar.</summary>
    private ContentPresenter? _menuBarPresenter;

    /// <summary>The three host controls, and their places in the template.</summary>
    private readonly ShellHostLayer _hosts = new();

    /// <summary>
    /// Initializes a new instance of <see cref="ShellWindow"/>, with its three host controls.
    /// </summary>
    public ShellWindow()
    {
        _hosts.IsModalChanged += OnIsModalChanged;
    }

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
    /// Gets or sets the application's own items after the title, such as a search box or a few
    /// <see cref="ShellTitleBarButton"/>s. They take the room left between the title and
    /// <see cref="TitleBarTrailingContent"/>.
    /// </summary>
    public object? TitleBarLeadingContent
    {
        get => GetValue(TitleBarLeadingContentProperty);
        set => SetValue(TitleBarLeadingContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the application's own items before the window buttons, such as an account button: a
    /// <see cref="ShellTitleBarButton"/> is as high as the bar, like the window buttons beside it.
    /// </summary>
    public object? TitleBarTrailingContent
    {
        get => GetValue(TitleBarTrailingContentProperty);
        set => SetValue(TitleBarTrailingContentProperty, value);
    }

    /// <summary>
    /// Gets or sets the height of the title bar. Defaults to 44.
    /// </summary>
    public double TitleBarHeight
    {
        get => GetValue(TitleBarHeightProperty);
        set => SetValue(TitleBarHeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the menu bar, usually a <see cref="Menu"/>. There is none, and no room is taken, when it
    /// is <see langword="null"/>.
    /// </summary>
    public object? MenuBar
    {
        get => GetValue(MenuBarProperty);
        set => SetValue(MenuBarProperty, value);
    }

    /// <summary>
    /// Gets or sets where the menu bar is shown: in a row of its own below the title bar, or in the title
    /// bar after the title. Defaults to <see cref="ShellMenuBarPlacement.BelowTitleBar"/>.
    /// </summary>
    public ShellMenuBarPlacement MenuBarPlacement
    {
        get => GetValue(MenuBarPlacementProperty);
        set => SetValue(MenuBarPlacementProperty, value);
    }

    /// <summary>
    /// Gets or sets the navigation bar, usually a
    /// <see cref="Enigma.Avalonia.Desktop.Controls.Navigation.NavigationView"/>. There is none, and no room is
    /// taken, when it is <see langword="null"/>.
    /// </summary>
    public object? NavigationBar
    {
        get => GetValue(NavigationBarProperty);
        set => SetValue(NavigationBarProperty, value);
    }

    /// <summary>
    /// Gets or sets the side of the content the navigation bar sits on. Defaults to <see cref="Dock.Left"/>.
    /// </summary>
    /// <remarks>
    /// A rail added with <c>AddNavigationBar</c> follows the side: it lies down at the top and at the bottom,
    /// and draws its separator towards the content. A bar set through <see cref="NavigationBar"/> is placed
    /// and otherwise left as it is.
    /// </remarks>
    public Dock NavigationBarPlacement
    {
        get => GetValue(NavigationBarPlacementProperty);
        set => SetValue(NavigationBarPlacementProperty, value);
    }

    /// <summary>
    /// Gets or sets the status bar, usually a <see cref="ShellStatusBar"/>. There is none, and no room is
    /// taken, when it is <see langword="null"/>.
    /// </summary>
    public object? StatusBar
    {
        get => GetValue(StatusBarProperty);
        set => SetValue(StatusBarProperty, value);
    }

    /// <summary>
    /// Gets or sets the content of the panel on the right of the window's content. There is no panel, and no
    /// button for it in the title bar, when it is <see langword="null"/>.
    /// </summary>
    public object? RightPanel
    {
        get => GetValue(RightPanelProperty);
        set => SetValue(RightPanelProperty, value);
    }

    /// <summary>
    /// Gets or sets the title written at the top of the right panel, beside its close button.
    /// </summary>
    public string? RightPanelTitle
    {
        get => GetValue(RightPanelTitleProperty);
        set => SetValue(RightPanelTitleProperty, value);
    }

    /// <summary>
    /// Gets or sets the width of the right panel. Defaults to 320.
    /// </summary>
    public double RightPanelWidth
    {
        get => GetValue(RightPanelWidthProperty);
        set => SetValue(RightPanelWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the right panel is shown. Defaults to <see langword="false"/>;
    /// binds two-way by default, since the panel's own close button and the title bar's toggle change it.
    /// </summary>
    public bool IsRightPanelOpen
    {
        get => GetValue(IsRightPanelOpenProperty);
        set => SetValue(IsRightPanelOpenProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the title bar has a button that opens and closes the right
    /// panel. Defaults to <see langword="true"/>; the button is there only while <see cref="RightPanel"/> is
    /// set.
    /// </summary>
    public bool IsRightPanelToggleVisible
    {
        get => GetValue(IsRightPanelToggleVisibleProperty);
        set => SetValue(IsRightPanelToggleVisibleProperty, value);
    }

    /// <summary>
    /// Gets the dialog the window shows over everything below its title bar. Hand it to
    /// <c>IContentDialogService.RegisterHost</c> at startup.
    /// </summary>
    public ContentDialogControl DialogHost => _hosts.Dialog;

    /// <summary>
    /// Gets the overlay the window shows over everything below its title bar. Hand it to
    /// <c>IOverlayService.RegisterHost</c> at startup.
    /// </summary>
    public Overlay OverlayHost => _hosts.Overlay;

    /// <summary>
    /// Gets the info bar the window shows over everything below its title bar. Hand it to
    /// <c>IInfoBarService.RegisterHost</c> at startup.
    /// </summary>
    public InfoBarControl InfoBarHost => _hosts.InfoBar;

    /// <summary>
    /// Gets the key the theme is looked up with: <see cref="ShellWindow"/>, for this class and for every
    /// window an application derives from it.
    /// </summary>
    protected override Type StyleKeyOverride => typeof(ShellWindow);

    /// <summary>
    /// Finds the parts of the template the window acts on, listens to its buttons, and puts the menu bar
    /// and the three hosts in their places.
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
        if (_rightPanelToggleButton is not null) _rightPanelToggleButton.Click -= OnRightPanelToggleClick;
        if (_rightPanelCloseButton is not null) _rightPanelCloseButton.Click -= OnRightPanelCloseClick;

        _frame = e.NameScope.Find<Border>(FramePartName);
        _titleBar = e.NameScope.Find<Control>(TitleBarPartName);
        _minimizeButton = e.NameScope.Find<Button>(MinimizeButtonPartName);
        _maximizeButton = e.NameScope.Find<Button>(MaximizeButtonPartName);
        _closeButton = e.NameScope.Find<Button>(CloseButtonPartName);
        _rightPanelToggleButton = e.NameScope.Find<Button>(RightPanelToggleButtonPartName);
        _rightPanelCloseButton = e.NameScope.Find<Button>(RightPanelCloseButtonPartName);

        if (_titleBar is not null) _titleBar.PointerPressed += OnTitleBarPointerPressed;
        if (_minimizeButton is not null) _minimizeButton.Click += OnMinimizeClick;
        if (_maximizeButton is not null) _maximizeButton.Click += OnMaximizeClick;
        if (_closeButton is not null) _closeButton.Click += OnCloseClick;
        if (_rightPanelToggleButton is not null) _rightPanelToggleButton.Click += OnRightPanelToggleClick;
        if (_rightPanelCloseButton is not null) _rightPanelCloseButton.Click += OnRightPanelCloseClick;

        // The menu bar is a control, and a control has one parent: it leaves its place in the previous
        // template before it takes its place in this one. The hosts do the same.
        if (_titleBarMenuPresenter is not null) _titleBarMenuPresenter.Content = null;
        if (_menuBarPresenter is not null) _menuBarPresenter.Content = null;
        _titleBarMenuPresenter = e.NameScope.Find<ContentPresenter>(TitleBarMenuPartName);
        _menuBarPresenter = e.NameScope.Find<ContentPresenter>(MenuBarPartName);

        _hosts.MoveTo(e.NameScope);

        PseudoClasses.Set(MaximizedPseudoClass, WindowState == WindowState.Maximized);
        UpdateMenuBar();
        UpdateRightPanel();
        UpdateModal();
        ApplyDrawnDecorationsTheme();
        FollowDrawnDecorations();
    }

    /// <summary>
    /// Keeps the window's pseudo-classes, the place of its menu bar and its corners in step with its
    /// properties.
    /// </summary>
    /// <param name="change">Details about the property that changed.</param>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == WindowStateProperty)
        {
            PseudoClasses.Set(MaximizedPseudoClass, WindowState == WindowState.Maximized);
            FollowDrawnDecorations();
        }
        else if (change.Property == BoundsProperty)
        {
            // The window is laid out inside what Avalonia draws around it: a change of its bounds is the
            // one sign it gets that those decorations came, or went.
            FollowDrawnDecorations();
        }
        else if (change.Property == CornerRadiusProperty)
        {
            UpdateCorners();
        }
        else if (change.Property == MenuBarProperty || change.Property == MenuBarPlacementProperty)
        {
            UpdateMenuBar();
        }
        else if (change.Property == RightPanelProperty || change.Property == IsRightPanelOpenProperty)
        {
            UpdateRightPanel();
        }
    }

    /// <summary>Looks for what Avalonia draws around the window, which is there once the window is shown.</summary>
    /// <param name="e">The event data.</param>
    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        FollowDrawnDecorations();
    }

    /// <summary>Lets go of what Avalonia drew around the window.</summary>
    /// <param name="e">The event data.</param>
    protected override void OnClosed(EventArgs e)
    {
        FollowDrawnDecorations(null);
        base.OnClosed(e);
    }

    /// <summary>
    /// Shows the menu bar where <see cref="MenuBarPlacement"/> says, after taking it out of the other place.
    /// </summary>
    private void UpdateMenuBar()
    {
        var inTitleBar = MenuBarPlacement == ShellMenuBarPlacement.InTitleBar;
        var place = inTitleBar ? _titleBarMenuPresenter : _menuBarPresenter;
        var other = inTitleBar ? _menuBarPresenter : _titleBarMenuPresenter;

        if (other is not null) other.Content = null;
        if (place is not null) place.Content = MenuBar;

        PseudoClasses.Set(MenuBelowPseudoClass, MenuBar is not null && !inTitleBar);
        PseudoClasses.Set(MenuInTitleBarPseudoClass, MenuBar is not null && inTitleBar);
    }

    /// <summary>Tells the theme whether there is a right panel, and whether it is open.</summary>
    private void UpdateRightPanel()
    {
        PseudoClasses.Set(RightPanelPseudoClass, RightPanel is not null);
        PseudoClasses.Set(RightPanelOpenPseudoClass, RightPanel is not null && IsRightPanelOpen);
    }

    /// <summary>Tells the theme whether a dialog or an overlay is open.</summary>
    private void UpdateModal() => PseudoClasses.Set(ModalPseudoClass, _hosts.IsModal);

    /// <summary>Follows the dialog and the overlay as they open and close.</summary>
    /// <param name="sender">The host layer.</param>
    /// <param name="e">The event data.</param>
    private void OnIsModalChanged(object? sender, EventArgs e) => UpdateModal();

    /// <summary>
    /// Gives the border and the shadow Avalonia draws itself, where the platform draws none, the look of
    /// this library and the corners of this window. The theme is set as a style would set it, so one the
    /// application gives the window wins.
    /// </summary>
    private void ApplyDrawnDecorationsTheme()
    {
        if (IsSet(WindowDecorationsThemeProperty)) return;

        if (ShellChrome.CreateDrawnDecorationsTheme(this) is { } theme)
            SetValue(WindowDecorationsThemeProperty, theme, BindingPriority.Style);
    }

    /// <summary>Follows what Avalonia draws around the window now, which may be nothing.</summary>
    private void FollowDrawnDecorations() => FollowDrawnDecorations(ShellChrome.FindDrawnDecorations(this));

    /// <summary>
    /// Follows the decorations Avalonia draws around the window, so that the window's corners are rounded
    /// while they have a border and square when they have none, as when the window is maximized, and so
    /// that the window is resized from next to its border and not from the whole room of its shadow.
    /// </summary>
    /// <param name="decorations">The decorations, or <see langword="null"/> when Avalonia draws none.</param>
    internal void FollowDrawnDecorations(WindowDrawnDecorations? decorations)
    {
        if (!ReferenceEquals(decorations, _drawnDecorations))
        {
            if (_drawnDecorations is not null) _drawnDecorations.PropertyChanged -= OnDrawnDecorationsPropertyChanged;
            _drawnDecorations = decorations;
            if (_drawnDecorations is not null) _drawnDecorations.PropertyChanged += OnDrawnDecorationsPropertyChanged;
        }

        UpdateCorners();
        UpdateResizeGrips();
    }

    /// <summary>
    /// Follows the border Avalonia draws around the window as it comes, goes, and changes thickness, and
    /// the room it keeps for the shadow: both are there in the normal state only.
    /// </summary>
    /// <param name="sender">The decorations.</param>
    /// <param name="e">Details about the property that changed.</param>
    private void OnDrawnDecorationsPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == WindowDrawnDecorations.HasBorderProperty || e.Property == WindowDrawnDecorations.FrameThicknessProperty)
            UpdateCorners();

        if (e.Property == WindowDrawnDecorations.FrameThicknessProperty || e.Property == WindowDrawnDecorations.ShadowThicknessProperty)
            UpdateResizeGrips();
    }

    /// <summary>
    /// Clips the window's content to the inside of the border Avalonia draws around it, and to its plain
    /// rectangle where Avalonia draws none.
    /// </summary>
    private void UpdateCorners()
    {
        if (_frame is null) return;

        _frame.CornerRadius = ShellChrome.ContentCornerRadius(
            CornerRadius,
            _drawnDecorations is { HasBorder: true },
            _drawnDecorations?.FrameThickness ?? default);
    }

    /// <summary>
    /// Keeps the band the window is resized from next to its border, where Avalonia draws the frame, and
    /// lets its corners reach along the edges: Avalonia resizes the window from the whole room it keeps
    /// for the shadow.
    /// </summary>
    private void UpdateResizeGrips()
    {
        if (_drawnDecorations is null || this.GetVisualParent() is not { } host) return;

        ShellChrome.NarrowResizeGrips(host, this, _drawnDecorations.FrameThickness, _drawnDecorations.ShadowThickness);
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
        if (!ShellChrome.IsPressOnTitleBar(e.Source, _titleBar)) return;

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

    /// <summary>Opens the right panel, or closes it when it is open. A binding on the property is kept.</summary>
    /// <param name="sender">The toggle button in the title bar.</param>
    /// <param name="e">The event data.</param>
    private void OnRightPanelToggleClick(object? sender, RoutedEventArgs e) => SetCurrentValue(IsRightPanelOpenProperty, !IsRightPanelOpen);

    /// <summary>Closes the right panel. A binding on the property is kept.</summary>
    /// <param name="sender">The close button of the panel.</param>
    /// <param name="e">The event data.</param>
    private void OnRightPanelCloseClick(object? sender, RoutedEventArgs e) => SetCurrentValue(IsRightPanelOpenProperty, false);
}
