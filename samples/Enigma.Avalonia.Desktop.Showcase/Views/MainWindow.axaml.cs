using Avalonia.Controls;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Avalonia.Desktop.Showcase.ViewModels;

namespace Enigma.Avalonia.Desktop.Showcase.Views;

/// <summary>The showcase's main window: a <see cref="ShellWindow"/>, which draws the title bar and owns the
/// dialog, overlay and info bar hosts the library's services drive. Its regions are added in
/// <c>App.axaml.cs</c>.</summary>
public partial class MainWindow : ShellWindow
{
    /// <summary>Set once the user has confirmed the close, so the second Close() goes through.</summary>
    private bool _forceClose;

    /// <summary>Set while the question is asked, so that closing again does not ask it twice.</summary>
    private bool _isAsking;

    /// <summary>Initializes a new instance of the <see cref="MainWindow"/> class.</summary>
    public MainWindow()
    {
        InitializeComponent();
        Closing += OnClosing;
    }

    /// <summary>Vetoes the close, has the ViewModel ask for confirmation, and closes for real if the user
    /// agrees.</summary>
    /// <param name="sender">The window.</param>
    /// <param name="e">The closing event data, cancelled on the first pass.</param>
    /// <remarks>
    /// <c>async void</c> is right here and almost nowhere else: an event handler cannot return a
    /// Task, so the close is vetoed synchronously and re-issued once the dialog has answered. The
    /// question reports its own failures, so none can escape here.
    /// </remarks>
    private async void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        if (_forceClose)
            return;

        e.Cancel = true;

        if (_isAsking || DataContext is not MainWindowViewModel vm)
            return;

        _isAsking = true;
        try
        {
            if (!await vm.ConfirmCloseAsync())
                return;
        }
        finally
        {
            _isAsking = false;
        }

        _forceClose = true;
        Close();
    }
}
