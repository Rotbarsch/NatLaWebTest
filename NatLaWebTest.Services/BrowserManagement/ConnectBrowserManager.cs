using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.Settings;

namespace NatLaWebTest.Services.BrowserManagement;

public class ConnectBrowserManager(NatLaPlayTestBrowserSettings settings) : BrowserManagerBase
{
    protected override Task<IBrowser> CreateBrowserAsync(IPlaywright playwright)
    {
        return playwright.Chromium.ConnectOverCDPAsync(settings.CdpEndpointUrl!);
    }

    protected override Task<IBrowserContext> CreateBrowserContextAsync(IBrowser browser)
    {
        return Task.FromResult(
            browser.Contexts.FirstOrDefault()
            ?? throw new InvalidOperationException(
                "No browser context is available on the connected browser."));
    }
}