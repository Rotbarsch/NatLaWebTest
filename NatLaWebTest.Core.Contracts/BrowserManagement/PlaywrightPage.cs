using Microsoft.Playwright;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

public class PlaywrightPage
{
    private readonly IPage _page;
    private PlaywrightBrowserDialog? _currentBrowserDialog;

    public PlaywrightBrowserDialog CurrentBrowserDialog
    {
        get
        {

            if (_currentBrowserDialog is null)
            {
                throw new InvalidOperationException("No browser dialog available.");
            }
            return _currentBrowserDialog;
        }
    }

    public bool HasOpenBrowserDialog => _currentBrowserDialog is not null;

    public PlaywrightPage(IPage page)
    {
        _page = page;

        _page.Dialog += (_, dialog) =>
        {
            _currentBrowserDialog = new PlaywrightBrowserDialog(dialog);
        };

        _page.DialogClosed += (_, _) =>
        {
            _currentBrowserDialog = null;
        };
    }

    public string Url => _page.Url;
    public IKeyboard Keyboard => _page.Keyboard;
    public ILocator Locator(string selector) => _page.Locator(selector);

    public async Task WaitForDialogAsync(TimeSpan timeout)
    {
        var deadline = DateTime.UtcNow + timeout;
        while (_currentBrowserDialog is null && DateTime.UtcNow < deadline)
        {
            await Task.Delay(10);
        }
    }

    public async Task GotoAsync(string url) => await _page.GotoAsync(url);
    public async Task<string> TitleAsync() => await _page.TitleAsync();
    public async Task EvaluateAsync(string script) => await _page.EvaluateAsync(script);
}
