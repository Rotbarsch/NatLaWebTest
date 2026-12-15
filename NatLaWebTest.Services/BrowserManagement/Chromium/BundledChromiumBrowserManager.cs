using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement.Chromium;

internal class BundledChromiumBrowserManager(NatLaPlayTestBrowserSettings settings) : BrowserManagerBase
{
    protected override bool ReuseExistingPage => false;

    protected override Task<IBrowser> CreateBrowserAsync(IPlaywright playwright)
    {
        return playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Args = settings.BrowserArguments,
            Headless = false,
        });
    }
}