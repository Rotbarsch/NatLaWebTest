using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement;

public static class BrowserManagerFactory
{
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
                throw new ArgumentOutOfRangeException(nameof(settings.BrowserMode), settings.BrowserMode, "Unsupported browser mode.");
        }
    }
}