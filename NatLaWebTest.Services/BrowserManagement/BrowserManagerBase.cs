using Microsoft.Playwright;

namespace NatLaWebTest.Services.BrowserManagement;

public abstract class BrowserManagerBase : IBrowserManager
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _browserContext;
    private bool _initialized;

    protected virtual bool OwnsBrowser => true;

    protected virtual bool ReuseExistingPage => true;

    public IBrowserContext BrowserContext => _browserContext
                                             ?? throw new InvalidOperationException("Browser context is not initialized.");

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

    public async Task<IPage> GetInitialPage()
    {
        var page = ReuseExistingPage ? GetOpenPages().FirstOrDefault() : null;
        return page ?? await BrowserContext.NewPageAsync();
    }

    public IPage[] GetOpenPages()
    {
        return [.. BrowserContext.Pages.Where(page => !page.IsClosed)];
    }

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