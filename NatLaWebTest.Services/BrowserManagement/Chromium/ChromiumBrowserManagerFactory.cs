using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement.Chromium;

internal static class ChromiumBrowserManagerFactory
{
    /// <summary>Creates the Chromium browser manager selected by the browser mode.</summary>
    /// <param name="settings">The browser configuration for Chromium.</param>
    /// <returns>The browser manager for the configured Chromium mode.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The browser mode is not supported for Chromium.</exception>
    public static IBrowserManager GetBrowserInitializer(NatLaPlayTestBrowserSettings settings)
    {
        switch (settings.BrowserMode)
        {
            case BrowserMode.Connect:
                return new ConnectedChromiumBrowserManager(settings);
            case BrowserMode.LaunchBundled:
                return new BundledChromiumBrowserManager(settings);
            case BrowserMode.LaunchInstalled:
                return new InstalledChromiumBrowserManager(settings);
            default:
                throw new ArgumentOutOfRangeException(nameof(settings.BrowserMode), settings.BrowserMode, $"Unsupported browser mode: {settings.BrowserType} {settings.BrowserMode}");
        }
    }
}