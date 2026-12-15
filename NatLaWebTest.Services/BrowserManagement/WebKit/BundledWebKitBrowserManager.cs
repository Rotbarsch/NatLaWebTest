using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement.WebKit;

internal class BundledWebKitBrowserManager(NatLaPlayTestBrowserSettings settings) : BrowserManagerBase
{
    protected override bool ReuseExistingPage => false;

    protected override Task<IBrowser> CreateBrowserAsync(IPlaywright playwright)
    {
        return playwright.Webkit.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Args = settings.BrowserArguments,
            Headless = false,
        });
    }
}