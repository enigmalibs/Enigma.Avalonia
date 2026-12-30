using System;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace Enigma.Avalonia.Desktop.Showcase.Services;

/// <summary>
/// Creates pages from the container. A factory is the one place where taking <see cref="IServiceProvider"/> is
/// right: which page to create is only known when the user navigates.
/// </summary>
/// <param name="services">The container the Views and ViewModels are registered in.</param>
public class PageFactory(IServiceProvider services) : IPageFactory
{
    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">The page type is not a <see cref="Control"/>.</exception>
    public Control Create(Type pageType, Type viewModelType)
    {
        if (services.GetRequiredService(pageType) is not Control page)
            throw new InvalidOperationException($"Page type {pageType} is not a Control.");

        page.DataContext = services.GetRequiredService(viewModelType);
        return page;
    }
}
