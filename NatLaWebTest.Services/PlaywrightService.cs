using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.BrowserManagement;
using NatLaWebTest.Core.Contracts.Settings;
using NatLaWebTest.Services.BrowserManagement;
using NatLaWebTest.Services.Interfaces;
using NUnit.Framework;

namespace NatLaWebTest.Services;

/// <summary>
///     Provides browser lifecycle and page operations using Playwright.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="PlaywrightService" /> class.
/// </remarks>
/// <param name="browserSettingsService">Service used to read the browser configuration.</param>
public class PlaywrightService(IBrowserSettingsService browserSettingsService) : IPlaywrightService, IAsyncDisposable, IDisposable
{
    private NatLaPlayTestBrowserSettings NatLaBrowserSettings => browserSettingsService.GetSettings();

    private readonly Dictionary<IPage, PlaywrightPage> _pages = [];
    private PlaywrightPage? _page;
    private IBrowserManager? _browserInitializer;
    private bool _initialized = false;

    /// <inheritdoc />
    /// <inheritdoc />
    public bool HasCurrentPage => _page is not null && _initialized;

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

    private IBrowserManager BrowserManager
    {
        get
        {
            if (_browserInitializer is null) throw new NotImplementedException("Browser initializer is not initialized.");
            return _browserInitializer;
        }
    }

    /// <inheritdoc />
    public async Task InitializeAsync()
    {
        _browserInitializer = BrowserManagerFactory.GetBrowserInitializer(NatLaBrowserSettings);
        await BrowserManager.InitializeAsync(NatLaBrowserSettings.DeviceEmulation);

        BrowserManager.BrowserContext.Page += async (_, page) =>
        {
            GetOrCreatePage(page);
        };

        foreach (var page in BrowserManager.GetOpenPages())
        {
            GetOrCreatePage(page);
        }

        var initialPage = await BrowserManager.GetInitialPage();
        _page = GetOrCreatePage(initialPage);

        _initialized = true;

        Assertions.SetDefaultExpectTimeout(NatLaBrowserSettings.DefaultExpectTimeout);
        Assertions.SetDefaultExpectToPassTimeout(NatLaBrowserSettings.DefaultExpectToPassTimeout);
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

        if (_page is not null)
        {
            _page.SwitchToMainFrame();
        }

        _page = GetOrCreatePage(matchingPages[0]);
    }

    /// <inheritdoc />
    public async Task SwitchToPageAsync(int index)
    {
        var pages = GetOpenPages();
        if (index < 0 || index >= pages.Length)
        {
            var message = pages.Length == 0
                ? "No open pages are available."
                : $"Page index must be between 0 and {pages.Length - 1}; found {pages.Length} open page(s).";
            throw new ArgumentOutOfRangeException(nameof(index), index, message);
        }

        if (_page is not null)
        {
            _page.SwitchToMainFrame();
        }

        _page = GetOrCreatePage(pages[index]);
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
    public async Task SendKeyboardTypingInputAsync(string input)
    {
        await CurrentPage.Keyboard.TypeAsync(input);
    }

    /// <inheritdoc />
    public async Task SendKeyAsync(string key)
    {
        await CurrentPage.Keyboard.PressAsync(key);
    }

    /// <inheritdoc />
    public async Task ExecuteJavaScriptAsync(string script)
    {
        await CurrentPage.EvaluateAsync(script);
    }

    /// <inheritdoc />
    public async Task SetCurrentPageViewPortAsync(int width, int height)
    {
        await CurrentPage.SetViewPort(width, height);
    }

    /// <inheritdoc />
    public async Task SetDeviceLocationAsync(float latitude, float longitude)
    {
        await BrowserManager.SetDeviceLocation(latitude, longitude);
    }

    /// <inheritdoc />
    public async Task SetDevicePermissionsAsync(string origin, IEnumerable<string> requestedPermissions)
    {
        await BrowserManager.SetDevicePermissions(origin, requestedPermissions);
    }

    /// <inheritdoc />
    public async Task RevokePermissionsAsync()
    {
        await BrowserManager.RevokePermissions();
    }

    /// <inheritdoc />
    public async Task ReloadCurrentPageAsync()
    {
        await CurrentPage.ReloadAsync();
    }

    /// <inheritdoc />
    public void SwitchToFrame(string frameLocator)
    {
        CurrentPage.SwitchToFrame(frameLocator);
    }

    /// <inheritdoc />
    public void SwitchToMainFrame()
    {
        CurrentPage.SwitchToMainFrame();
    }

    /// <inheritdoc />
    public async Task CloseCurrentPageAsync()
    {
        var currentPage = CurrentPage;
        var pages = GetOpenPages();
        var page = pages.FirstOrDefault(candidate =>
            _pages.TryGetValue(candidate, out var wrapper) && ReferenceEquals(wrapper, currentPage));
        if (page is null)
        {
            throw new InvalidOperationException("The current page is not open.");
        }

        if (pages.Length == 1)
        {
            throw new InvalidOperationException("Cannot close the last open page.");
        }

        try
        {
            await currentPage.CloseAsync();
        }
        finally
        {
            if (page.IsClosed)
            {
                _pages.Remove(page);
                var nextPage = GetOpenPages().FirstOrDefault();
                _page = nextPage is null ? null : GetOrCreatePage(nextPage);
                if (_page is not null)
                {
                    _page.SwitchToMainFrame();
                }
            }
        }

        if (_page is null)
        {
            throw new InvalidOperationException("No open pages remain after closing the current page.");
        }
    }

    /// <inheritdoc />
    public async Task CancelDownloadAsync(string fileName)
    {
        var download = CurrentPage.Downloads.SingleOrDefault(x => x.FileName == fileName);
        Assert.NotNull(download, "Download not found: " + fileName);

        await download!.CancelAsync();
    }

    /// <inheritdoc />
    public async Task SaveDownloadAsync(string fileName, string targetPath)
    {
        var download = CurrentPage.Downloads.SingleOrDefault(x => x.FileName == fileName);
        Assert.NotNull(download, "Download not found: " + fileName);

        await download!.SaveTo(targetPath);
    }

    /// <inheritdoc />
    public void AssertDownloadExists(string fileName)
    {
        var download = CurrentPage.Downloads.SingleOrDefault(x => x.FileName == fileName);
        Assert.NotNull(download, "Download not found: " + fileName);
    }

    /// <inheritdoc />
    public async Task<string> TakeScreenshotAsync()
    {
        var screenshotSettings = NatLaBrowserSettings.TestReport.ScreenshotSettings;
        if (screenshotSettings.EnableScreenshots)
        {

            return await CurrentPage.TakeScreenshotAsync(screenshotSettings.ScreenshotFormat, screenshotSettings.ScreenshotQuality);
        }

        return $"data:image/png;base64,";
    }

    /// <inheritdoc />
    public async Task NavigateToNextHistoryEntryAsync()
    {
        await CurrentPage.NavigateForwardAsync();
    }

    /// <inheritdoc />
    public async Task NavigateToPreviousHistoryEntryAsync()
    {
        await CurrentPage.NavigateBackAsync();
    }

    private IPage[] GetOpenPages()
    {
        if (!_initialized)
        {
            throw new InvalidOperationException("Browser context is not available.");
        }

        return BrowserManager.GetOpenPages();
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


    /// <summary>
    ///     Releases Playwright resources held by this service.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_browserInitializer != null) await _browserInitializer.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _browserInitializer?.Dispose();
        GC.SuppressFinalize(this);
    }
}