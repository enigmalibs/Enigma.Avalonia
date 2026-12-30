using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Enigma.Avalonia.Desktop.Controls;
using Enigma.Avalonia.Desktop.Services;
using Xunit;

namespace Enigma.Avalonia.Desktop.UnitTests.Services;

/// <summary>
/// A <see langword="null"/> host is refused at start-up, where the mistake is, and not by the first dialog with
/// a message about a missing registration.
/// </summary>
public sealed class HostRegistrationTests
{
    /// <summary>All five registrations refuse <see langword="null"/> and name their argument.</summary>
    [AvaloniaFact]
    public void RegisteringNull_Throws()
    {
        // The null-forgiving operators stand in for a caller without nullable reference types.
        Assert.Throws<ArgumentNullException>("dialog", () => new ContentDialogService().RegisterHost(null!));
        Assert.Throws<ArgumentNullException>("presenter", () => new OverlayService().RegisterHost(null!));
        Assert.Throws<ArgumentNullException>("infoBar", () => new InfoBarService().RegisterHost(null!));
        Assert.Throws<ArgumentNullException>("storageProvider", () => new FileDialogService().SetStorageProvider(null!));
        Assert.Throws<ArgumentNullException>("storageProvider", () => new FolderDialogService().SetStorageProvider(null!));
    }

    /// <summary>A refused registration leaves the host that is there in place.</summary>
    [AvaloniaFact]
    public async Task RegisteringNull_KeepsThePreviousHost()
    {
        Overlay host = new();
        OverlayService service = new();
        service.RegisterHost(host);

        // Null-forgiving as above.
        Assert.Throws<ArgumentNullException>(() => service.RegisterHost(null!));

        await service.ShowAsync(new TextBlock());
        Assert.True(host.IsOpen);
    }
}
