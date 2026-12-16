using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.Settings;
using NatLaWebTest.Core.Contracts.Settings.DeviceEmulation;

namespace NatLaWebTest.Services.BrowserManagement.Chromium;

internal class ConnectedChromiumBrowserManager(NatLaPlayTestBrowserSettings settings) : BrowserManagerBase
{
    protected override bool OwnsBrowser => false;

    protected override Task<IBrowser> CreateBrowserAsync(IPlaywright playwright)
    {
        if (string.IsNullOrEmpty(settings.CdpEndpointUrl))
        {
            throw new InvalidOperationException($"For connecting to a running browser, the CDP endpoint URL ({nameof(NatLaPlayTestBrowserSettings.CdpEndpointUrl)} in rotbarsch.reqnroll.json) must be specified.");
        }

        return playwright.Chromium.ConnectOverCDPAsync(settings.CdpEndpointUrl!);
    }

    protected override Task<IBrowserContext> CreateBrowserContextAsync(IBrowser browser, DeviceEmulationSettings? deviceEmulationSettings = null)
    {
        return Task.FromResult(
            browser.Contexts.FirstOrDefault()
            ?? throw new InvalidOperationException(
                "No browser context is available on the connected browser."));
    }
}