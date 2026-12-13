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
    private IBrowserContext? _context;
    private readonly Dictionary<IPage, PlaywrightPage> _pages = [];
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


        await CurrentPage.SendKeyboardTypingAsync(input);
    }

    /// <inheritdoc />
    public async Task SendKeyAsync(string key)
    {
        await CurrentPage.SendKeyAsync(key);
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
        _context = await _browser.NewContextAsync();
        var page = await _context.NewPageAsync();
        _page = new PlaywrightPage(page);
        _pages.Add(page, _page);
        _initialized = true;

        Assertions.SetDefaultExpectTimeout(browserSettingsService.GetDefaultExpectTimeout());
        Assertions.SetDefaultExpectToPassTimeout(browserSettingsService.GetDefaultExpectToPassTimeout());

    }

    /// <inheritdoc />
    public async Task NavigateToAsync(string url)
    {
        await CurrentPage.GotoAsync(url);
    }

    /// <inheritdoc />
    public async Task SwitchToPageAsync(string title)
    {
        ArgumentNullException.ThrowIfNull(title);

        var pages = GetOpenPages();
        var matches = await Task.WhenAll(pages.Select(async page =>
            (Page: page, Title: await page.TitleAsync())));
        var matchingPages = matches
            .Where(match => string.Equals(match.Title, title, StringComparison.Ordinal))
            .Select(match => match.Page)
            .ToArray();

        if (matchingPages.Length == 0)
        {
            throw new InvalidOperationException($"No open page has the title '{title}'.");
        }

        if (matchingPages.Length > 1)
        {
            throw new InvalidOperationException($"More than one open page has the title '{title}'. Select a page by index instead.");
        }

        _page = GetOrCreatePage(matchingPages[0]);
    }

    /// <inheritdoc />
    public Task SwitchToPageAsync(int index)
    {
        var pages = GetOpenPages();
        if (index < 0 || index >= pages.Length)
        {
            var message = pages.Length == 0
                ? "No open pages are available."
                : $"Page index must be between 0 and {pages.Length - 1}; found {pages.Length} open page(s).";
            throw new ArgumentOutOfRangeException(nameof(index), index, message);
        }

        _page = GetOrCreatePage(pages[index]);
        return Task.CompletedTask;
    }

    private IPage[] GetOpenPages()
    {
        if (_context is null || !_initialized)
        {
            throw new InvalidOperationException("Browser context is not available.");
        }

        return _context.Pages.Where(page => !page.IsClosed).ToArray();
    }

    private PlaywrightPage GetOrCreatePage(IPage page)
    {
        if (!_pages.TryGetValue(page, out var playwrightPage))
        {
            playwrightPage = new PlaywrightPage(page);
            _pages.Add(page, playwrightPage);
        }

        return playwrightPage;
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