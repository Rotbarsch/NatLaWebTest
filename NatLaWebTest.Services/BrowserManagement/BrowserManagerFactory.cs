using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement;

public static class BrowserManagerFactory
{
    public static IBrowserManager GetBrowserInitializer(NatLaPlayTestBrowserSettings settings)
    {
        switch (settings.BrowserMode)
        {
            case BrowserMode.Connect:
                return new ConnectBrowserManager(settings);
            case BrowserMode.LaunchBundled:
                return new BundledBrowserManager(settings);
            case BrowserMode.LaunchInstalled:
                return new InstalledBrowserManager(settings);
            default:
                throw new ArgumentOutOfRangeException(nameof(settings.BrowserMode), settings.BrowserMode, "Unsupported browser mode.");
        }
    }
}