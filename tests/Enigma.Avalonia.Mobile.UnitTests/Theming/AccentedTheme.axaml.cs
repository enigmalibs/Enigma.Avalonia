using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Enigma.Avalonia.Mobile.UnitTests.Theming;

/// <summary>The documented XAML form of the accent, as an application would compile it.</summary>
public partial class AccentedTheme : ResourceDictionary
{
    /// <summary>Loads the compiled dictionary.</summary>
    public AccentedTheme() => AvaloniaXamlLoader.Load(this);
}
