using Enigma.Avalonia.Desktop.Services;
using Enigma.Avalonia.Desktop.Showcase.LookLab;
using Enigma.Avalonia.Desktop.Showcase.Services;
using Enigma.Avalonia.Desktop.Showcase.ViewModels;
using Enigma.Avalonia.Desktop.Showcase.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Enigma.Avalonia.Desktop.Showcase;

/// <summary>Registers the showcase's services, pages and ViewModels.</summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>Registers the library's six services.</summary>
        /// <remarks>
        /// All six are singletons because all six hold process-wide state: three of them own a host
        /// control registered once at startup, two own the window's storage provider, and the
        /// navigation service owns the rail's items and the current page. This method is the whole
        /// integration surface — a consumer application copies it verbatim.
        /// </remarks>
        public void AddEnigmaServices()
        {
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IContentDialogService, ContentDialogService>();
            services.AddSingleton<IOverlayService, OverlayService>();
            services.AddSingleton<IInfoBarService, InfoBarService>();
            services.AddSingleton<IFileDialogService, FileDialogService>();
            services.AddSingleton<IFolderDialogService, FolderDialogService>();
        }

        /// <summary>Registers the main window, the page factory, the failure reporter, the shell settings and regions, and every page View and ViewModel.</summary>
        /// <remarks>
        /// Views are transient and ViewModels are singletons, deliberately: navigating back to a page
        /// builds a fresh Control but re-attaches the ViewModel it had before, so a page's state
        /// survives leaving it while its visual tree does not leak.
        /// </remarks>
        public void AddPagesAndViewModels()
        {
            services.AddSingleton<MainWindow>();
            services.AddSingleton<IPageFactory, PageFactory>();
            services.AddSingleton<FailureReporter>();
            services.AddSingleton<ShellSettings>();
            services.AddSingleton<ShellRegions>();

            services.AddTransient<HomePageView>();
            services.AddTransient<BaseControlsPageView>();
            services.AddTransient<EditorsTestingPageView>();
            services.AddTransient<DialogsTestingPageView>();
            services.AddTransient<ServicesTestingPageView>();
            services.AddTransient<RibbonTestingPageView>();
            services.AddTransient<DockingTestingPageView>();
            services.AddTransient<NavigationDemoPageView>();
            services.AddTransient<ShellDemoPageView>();
            services.AddTransient<CollectionViewPageView>();
            services.AddTransient<ChartsPageView>();
            services.AddTransient<SettingsPageView>();

            // Reachable only from the Navigation page, so it has no rail item — but it is resolved the
            // same way, which is what makes NavigateToAsync work for a page the rail never lists.
            services.AddTransient<DummyPageView>();

            // Temporary (FEATURE-AA4E): the look lab. Goes with the LookLab folder.
            services.AddTransient<LookLabPageView>();
            services.AddSingleton<LookLabPageViewModel>();

            // The content of the window's right panel: not a page, and created the same way.
            services.AddTransient<PageInfoPanelView>();

            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<HomePageViewModel>();
            services.AddSingleton<BaseControlsPageViewModel>();
            services.AddSingleton<EditorsTestingPageViewModel>();
            services.AddSingleton<DialogsTestingPageViewModel>();
            services.AddSingleton<ServicesTestingPageViewModel>();
            services.AddSingleton<DialogDemoViewModel>();
            services.AddSingleton<OverlayDemoViewModel>();
            services.AddSingleton<InfoBarDemoViewModel>();
            services.AddSingleton<RibbonTestingPageViewModel>();
            services.AddSingleton<DockingTestingPageViewModel>();
            services.AddSingleton<NavigationDemoPageViewModel>();
            services.AddSingleton<ShellDemoPageViewModel>();
            services.AddSingleton<PageInfoViewModel>();
            services.AddSingleton<CollectionViewPageViewModel>();
            services.AddSingleton<ChartsPageViewModel>();
            services.AddSingleton<SettingsPageViewModel>();
            services.AddSingleton<DummyPageViewModel>();
        }
    }
}
