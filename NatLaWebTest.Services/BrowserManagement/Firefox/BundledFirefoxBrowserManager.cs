using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement.Firefox;

internal class BundledFirefoxBrowserManager(NatLaPlayTestBrowserSettings settings) : BrowserManagerBase
{
    protected override bool ReuseExistingPage => false;

    protected override Task<IBrowser> CreateBrowserAsync(IPlaywright playwright)
    {
        return playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Args = settings.BrowserArguments,
            Headless = false,
        });
    }
}
