using NatLaWebTest.Core.Contracts.Settings;
using NatLaWebTest.Services.BrowserManagement.Chromium;
using NatLaWebTest.Services.BrowserManagement.Firefox;
using NatLaWebTest.Services.BrowserManagement.WebKit;

namespace NatLaWebTest.Services.BrowserManagement;

/// <summary>
///     Creates browser managers for configured browser engines and launch modes.
/// </summary>
public static class BrowserManagerFactory
{
    /// <summary>Creates the browser manager selected by the supplied settings.</summary>
    /// <param name="settings">The browser configuration used to select and initialize the manager.</param>
    /// <returns>The browser manager for the configured browser engine and mode.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The browser type is not supported.</exception>
    public static IBrowserManager GetBrowserInitializer(NatLaPlayTestBrowserSettings settings)
    {
        switch (settings.BrowserType)
        {
            case BrowserType.Chromium:
                return ChromiumBrowserManagerFactory.GetBrowserInitializer(settings);

            case BrowserType.WebKit:
                return WebKitBrowserManagerFactory.GetBrowserInitializer(settings);

            case BrowserType.Firefox:
                return FirefoxBrowserManagerFactory.GetBrowserInitializer(settings);

            default:
                throw new ArgumentOutOfRangeException(nameof(settings.BrowserType), settings.BrowserType, "Unsupported browser type.");
        }
    }
}