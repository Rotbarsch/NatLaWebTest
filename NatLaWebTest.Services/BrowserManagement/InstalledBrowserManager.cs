using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement;

public class InstalledBrowserManager(NatLaPlayTestBrowserSettings settings) : BrowserManagerBase
{
    protected override Task<IBrowser> CreateBrowserAsync(IPlaywright playwright)
    {
        return playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Args = settings.BrowserArguments,
            Headless = false,
            ExecutablePath = settings.BrowserExecutablePath
        });
    }
}