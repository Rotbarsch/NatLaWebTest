using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.BrowserDialogs;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

/// <summary>
///     Wraps a Playwright page.
/// </summary>
public class PlaywrightPage
{
    private readonly IPage _page;

    /// <summary>
    ///     Gets or sets the action invoked when a browser dialog opens.
    /// </summary>
    public Func<PlaywrightBrowserDialog, Task> DialogAction { get; set; }

    /// <summary>
    ///     Initializes a new instance of the <see cref="PlaywrightPage" /> class.
    /// </summary>
    /// <param name="page">The Playwright page to wrap.</param>
    public PlaywrightPage(IPage page)
    {
        _page = page;

        DialogAction = async (d) =>
        {
            // Default behavior of Playwright
            if (d.DialogType == BrowserDialogType.BeforeUnload)
            {
                await d.AcceptAsync();
            }
            else
            {
                await d.DismissAsync();
            }
        };

        _page.Dialog += async (_, dialog) =>
        {
            await DialogAction.Invoke(new PlaywrightBrowserDialog(dialog));
        };
    }

    /// <summary>Gets the current page URL.</summary>
    public string Url => _page.Url;

    /// <summary>Gets the page keyboard API.</summary>
    public IKeyboard Keyboard => _page.Keyboard;

    /// <summary>Gets a Playwright locator for the specified selector.</summary>
    /// <param name="selector">The CSS or Playwright locator selector.</param>
    /// <returns>The Playwright locator for matching elements.</returns>
    public ILocator Locator(string selector) => _page.Locator(selector);

    /// <summary>Navigates to a URL.</summary>
    /// <param name="url">The URL to navigate to.</param>
    public async Task GotoAsync(string url) => await _page.GotoAsync(url);

    /// <summary>Gets the current page title.</summary>
    /// <returns>The current page title.</returns>
    public async Task<string> TitleAsync() => await _page.TitleAsync();

    /// <summary>Evaluates JavaScript in the page.</summary>
    /// <param name="script">The JavaScript code to evaluate.</param>
    public Task EvaluateAsync(string script) => _page.EvaluateAsync(script);

    /// <summary>Sets the current page viewport size.</summary>
    /// <param name="width">The viewport width in pixels.</param>
    /// <param name="height">The viewport height in pixels.</param>
    public async Task SetViewPort(int width, int height) => await _page.SetViewportSizeAsync(width, height);

}
