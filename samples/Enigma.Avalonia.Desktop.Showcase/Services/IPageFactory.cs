using System;
using Avalonia.Controls;

namespace Enigma.Avalonia.Desktop.Showcase.Services;

/// <summary>Creates the application's pages.</summary>
/// <remarks>
/// A ViewModel that opens pages depends on this rather than on the container: its constructor then says what
/// it needs, and a test can hand it a factory of its own.
/// </remarks>
public interface IPageFactory
{
    /// <summary>Creates a page and attaches its ViewModel.</summary>
    /// <param name="pageType">The page's View type, a registered <see cref="Control"/>.</param>
    /// <param name="viewModelType">The page's registered ViewModel type.</param>
    /// <returns>The page, with its DataContext set.</returns>
    Control Create(Type pageType, Type viewModelType);
}
