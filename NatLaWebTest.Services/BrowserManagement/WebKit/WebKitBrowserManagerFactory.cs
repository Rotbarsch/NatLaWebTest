using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement.WebKit;

internal static class WebKitBrowserManagerFactory
{
    /// <summary>Creates the WebKit browser manager selected by the browser mode.</summary>
    /// <param name="settings">The browser configuration for WebKit.</param>
    /// <returns>The browser manager for the configured WebKit mode.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The browser mode is not supported for WebKit.</exception>
    public static IBrowserManager GetBrowserInitializer(NatLaPlayTestBrowserSettings settings)
    {
        switch (settings.BrowserMode)
        {
            case BrowserMode.LaunchBundled:
                return new BundledWebKitBrowserManager(settings);
            default:
                throw new ArgumentOutOfRangeException(nameof(settings.BrowserMode), settings.BrowserMode, $"Unsupported browser mode: {settings.BrowserType} {settings.BrowserMode}");
        }
    }
}