using Microsoft.Playwright;

namespace NatLaWebTest.Services.BrowserManagement;

/// <summary>
///     Provides common Playwright browser initialization and disposal behavior.
/// </summary>
public abstract class BrowserManagerBase : IBrowserManager
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _browserContext;
    private bool _initialized;

    protected virtual bool OwnsBrowser => true;

    protected virtual bool ReuseExistingPage => true;

    /// <summary>Gets the initialized browser context.</summary>
    /// <exception cref="InvalidOperationException">The browser context has not been initialized.</exception>
    public IBrowserContext BrowserContext => _browserContext
                                             ?? throw new InvalidOperationException("Browser context is not initialized.");

    /// <summary>Creates Playwright, the browser, and the browser context.</summary>
    /// <exception cref="NotImplementedException">The browser manager has already been initialized.</exception>
    public async Task InitializeAsync()
    {
        if (_initialized)
        {
            throw new NotImplementedException($"There already is an initialized browser context.");
        }

        _playwright = await Playwright.CreateAsync();
        _browser = await CreateBrowserAsync(_playwright);
        _browserContext = await CreateBrowserContextAsync(_browser);
        _initialized = true;
    }

    protected abstract Task<IBrowser> CreateBrowserAsync(IPlaywright playwright);

    protected virtual Task<IBrowserContext> CreateBrowserContextAsync(IBrowser browser)
    {
        return browser.NewContextAsync();
    }

    /// <summary>Gets an existing open page or creates the initial browser page.</summary>
    /// <returns>The initial page for the scenario.</returns>
    public async Task<IPage> GetInitialPage()
    {
        var page = ReuseExistingPage ? GetOpenPages().FirstOrDefault() : null;
        return page ?? await BrowserContext.NewPageAsync();
    }

    /// <summary>Gets all currently open pages in the browser context.</summary>
    /// <returns>The open, non-closed browser pages.</returns>
    public IPage[] GetOpenPages()
    {
        return [.. BrowserContext.Pages.Where(page => !page.IsClosed)];
    }

    /// <inheritdoc />
    public virtual async ValueTask DisposeAsync()
    {
        try
        {
            if (OwnsBrowser && _browser is not null)
            {
                await _browser.CloseAsync();
            }
        }
        finally
        {
            _playwright?.Dispose();
            GC.SuppressFinalize(this);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        try
        {
            if (OwnsBrowser && _browser is not null)
            {
                _browser.CloseAsync().GetAwaiter().GetResult();
            }
        }
        finally
        {
            _playwright?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}