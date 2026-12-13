using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.BrowserManagement;
using NatLaWebTest.Core.Contracts.Settings;
using NatLaWebTest.Services.Interfaces;

namespace NatLaWebTest.Services;

/// <summary>
///     Provides browser lifecycle and page operations using Playwright.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="PlaywrightService" /> class.
/// </remarks>
/// <param name="browserSettingsService">Service used to read the browser configuration.</param>
public class PlaywrightService(IBrowserSettingsService browserSettingsService) : IPlaywrightService, IDisposable
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private PlaywrightPage? _page;
    private bool _initialized = false;

    /// <inheritdoc />
    public PlaywrightPage CurrentPage
    {
        get
        {
            if (_page is null || !_initialized)
            {
                throw new InvalidOperationException("Current page is not available.");
            }
            return _page;
        }
    }

    /// <inheritdoc />
    public async Task SendKeyboardTypingInputAsync(string input)
    {


        await CurrentPage.Keyboard.TypeAsync(input);
    }

    /// <inheritdoc />
    public async Task SendKeyAsync(string key)
    {
        await CurrentPage.Keyboard.PressAsync(key);
    }

    /// <summary>
    ///     Gets the current Playwright browser. Throws when the browser is not initialized.
    /// </summary>
    public IBrowser Browser
    {
        get
        {
            if (_browser is null || !_initialized)
            {
                throw new InvalidOperationException("Browser is not available.");
            }

            return _browser;

        }
    }

    /// <inheritdoc />
    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();

        var browserMode = browserSettingsService.GetBrowserMode();

        _browser = await GetBrowser(browserMode);
        _initialized = true;
        _page = new PlaywrightPage(await _browser.NewPageAsync());

        Assertions.SetDefaultExpectTimeout(browserSettingsService.GetDefaultExpectTimeout());
        Assertions.SetDefaultExpectToPassTimeout(browserSettingsService.GetDefaultExpectToPassTimeout());

    }

    /// <inheritdoc />
    public async Task NavigateToAsync(string url)
    {
        await CurrentPage.GotoAsync(url);
    }

    /// <inheritdoc />
    public string GetCurrentUrl()
    {
        return CurrentPage.Url;
    }

    /// <inheritdoc />
    public async Task<string> GetPageTitleAsync()
    {
        return await CurrentPage.TitleAsync();
    }

    /// <inheritdoc />
    public async Task ExecuteJavaScriptAsync(string script)
    {
        await CurrentPage.EvaluateAsync(script);
    }

    /// <summary>
    ///     Creates or connects to a browser according to the configured browser mode.
    /// </summary>
    /// <param name="browserMode">The browser launch or connection mode.</param>
    /// <returns>The configured browser instance.</returns>
    private async Task<IBrowser> GetBrowser(BrowserMode browserMode)
    {
        var browserExePath = browserSettingsService.GetBrowserExecutablePath();
        var cdpEndpointUrl = browserSettingsService.GetChromeDevToolProtocolEndpointUrl();

        if (!string.IsNullOrEmpty(browserExePath) && !string.IsNullOrEmpty(cdpEndpointUrl))
        {
            throw new InvalidOperationException("Both BrowserExecutablePath and CdpEndpointUrl are specified. Please specify only one.");
        }

        if (browserMode == BrowserMode.Connect && string.IsNullOrEmpty(cdpEndpointUrl))
        {
            throw new InvalidOperationException("Chrome DevTools Protocol Endpoint URL (CdpEndpointUrl in rotbarsch.reqnroll.json) is required when connecting to an existing browser instance.");
        }

        if (browserMode == BrowserMode.LaunchInstalled && string.IsNullOrEmpty(browserExePath))
        {
            throw new InvalidOperationException("Browser executable path (BrowserExecutablePath in rotbarsch.reqnroll.json) is required when launching an installed browser.");
        }

        if (browserMode == BrowserMode.Connect)
        {
            return await _playwright!.Chromium.ConnectOverCDPAsync(cdpEndpointUrl!);
        }

        var launchOptions = new BrowserTypeLaunchOptions
        {
            Args = browserSettingsService.GetBrowserArguments(),
            Headless = false,

        };

        switch (browserMode)
        {
            case BrowserMode.LaunchBundled:
                // Nothing to do
                break;
            case BrowserMode.LaunchInstalled:
                launchOptions.ExecutablePath = browserExePath;
                break;
        }

        return await _playwright!.Chromium.LaunchAsync(launchOptions);
    }

    /// <summary>
    ///     Releases Playwright resources held by this service.
    /// </summary>
    public void Dispose()
    {
        _playwright?.Dispose();
        GC.SuppressFinalize(this);
    }
}