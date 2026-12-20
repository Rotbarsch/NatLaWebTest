using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement.Firefox;

internal class InstalledFirefoxBrowserManager(NatLaPlayTestBrowserSettings settings) : BrowserManagerBase
{
    protected override Task<IBrowser> CreateBrowserAsync(IPlaywright playwright)
    {
        if (string.IsNullOrEmpty(settings.BrowserExecutablePath))
        {
            throw new InvalidOperationException($"The browser executable path is not specified. Define in rotbarsch.reqnroll.json under {nameof(NatLaPlayTestBrowserSettings.BrowserExecutablePath)}.");
        }

        return playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Args = settings.BrowserArguments,
            Headless = false,
            ExecutablePath = settings.BrowserExecutablePath
        });
    }
}