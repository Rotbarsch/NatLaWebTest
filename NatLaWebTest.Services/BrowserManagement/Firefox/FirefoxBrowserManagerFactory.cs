using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement.Firefox;

internal static class FirefoxBrowserManagerFactory
{
    /// <summary>Creates the Firefox browser manager selected by the browser mode.</summary>
    /// <param name="settings">The browser configuration for Firefox.</param>
    /// <returns>The browser manager for the configured Firefox mode.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The browser mode is not supported for Firefox.</exception>
    public static IBrowserManager GetBrowserInitializer(NatLaPlayTestBrowserSettings settings)
    {
        switch (settings.BrowserMode)
        {
            case BrowserMode.LaunchBundled:
                return new BundledFirefoxBrowserManager(settings);

            case BrowserMode.LaunchInstalled:
                return new InstalledFirefoxBrowserManager(settings);

            default:
                throw new ArgumentOutOfRangeException(nameof(settings.BrowserMode), settings.BrowserMode, $"Unsupported browser mode: {settings.BrowserType} {settings.BrowserMode}");
        }
    }
}
