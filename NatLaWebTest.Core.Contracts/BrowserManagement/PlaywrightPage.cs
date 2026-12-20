using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.BrowserDialogs;
using NatLaWebTest.Core.Contracts.Settings.TestReport;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

/// <summary>
///     Wraps a Playwright page.
/// </summary>
public class PlaywrightPage
{
    private readonly IPage _page;
    private IFrameLocator? _frameLocator;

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

        _page.Download += async (_, download) =>
        {
            Downloads.Add(new PlaywrightDownload(download));
        };
    }

    /// <summary>
    ///     Gets or sets the action invoked when a browser dialog opens.
    /// </summary>
    public Func<PlaywrightBrowserDialog, Task> DialogAction { get; set; }

    /// <summary>
    ///     Gets or sets downloads triggered by the current page.
    /// </summary>
    public List<PlaywrightDownload> Downloads { get; set; } = [];

    /// <summary>Gets the current page URL.</summary>
    public string Url => _page.Url;

    /// <summary>Gets the page keyboard API.</summary>
    public IKeyboard Keyboard => _page.Keyboard;

    /// <summary>Gets a Playwright locator for the specified selector.</summary>
    /// <param name="selector">The CSS or Playwright locator selector.</param>
    /// <returns>The Playwright locator for matching elements in the active frame.</returns>
    public ILocator Locator(string selector) => _frameLocator?.Locator(selector) ?? _page.Locator(selector);

    /// <summary>Sets the active frame to the iframe matching the specified locator.</summary>
    /// <param name="frameLocator">The CSS or Playwright locator for the iframe.</param>
    public void SwitchToFrame(string frameLocator)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(frameLocator);
        _frameLocator = _page.FrameLocator(frameLocator);
    }

    /// <summary>Resets the active frame to the main page frame.</summary>
    public void SwitchToMainFrame()
    {
        _frameLocator = null;
    }

    /// <summary>Navigates to a URL.</summary>
    /// <param name="url">The URL to navigate to.</param>
    public async Task GotoAsync(string url) => await _page.GotoAsync(url);

    /// <summary>Gets the current page title.</summary>
    /// <returns>The current page title.</returns>
    public async Task<string> GetTitleAsync() => await _page.TitleAsync();

    /// <summary>Evaluates JavaScript in the page.</summary>
    /// <param name="script">The JavaScript code to evaluate.</param>
    public Task EvaluateAsync(string script) => _page.EvaluateAsync(script);

    /// <summary>Sets the current page viewport size.</summary>
    /// <param name="width">The viewport width in pixels.</param>
    /// <param name="height">The viewport height in pixels.</param>
    public async Task SetViewPortAsync(int width, int height) => await _page.SetViewportSizeAsync(width, height);

    /// <summary>Gets the current page viewport width.</summary>
    /// <returns>The viewport width in pixels, or <c>-1</c> when unavailable.</returns>
    public int GetWidth()
    {
        return _page.ViewportSize?.Width ?? -1;
    }

    /// <summary>Gets the current page viewport height.</summary>
    /// <returns>The viewport height in pixels, or <c>-1</c> when unavailable.</returns>
    public int GetHeight()
    {
        return _page.ViewportSize?.Height ?? -1;
    }

    /// <summary>Scrolls the page to the specified offsets.</summary>
    /// <param name="scrollX">The horizontal scroll offset in pixels.</param>
    /// <param name="scrollY">The vertical scroll offset in pixels.</param>
    public async Task ScrollToAsync(double scrollX, double scrollY)
    {
        await _page.EvaluateAsync($"window.scrollTo({scrollX}, {scrollY});");
    }

    /// <summary>Scrolls the page by the specified horizontal and vertical distances.</summary>
    /// <param name="scrollX">The horizontal distance in pixels.</param>
    /// <param name="scrollY">The vertical distance in pixels.</param>
    public async Task ScrollByAsync(int scrollX, int scrollY)
    {
        await _page.EvaluateAsync($"window.scrollBy({scrollX}, {scrollY});");
    }

    /// <summary>Gets the current horizontal and vertical scroll offsets.</summary>
    /// <returns>The current page scroll position.</returns>
    public async Task<ScrollPosition> GetScrollPositionAsync()
    {
        var result = await _page.EvaluateAsync<ScrollPosition>("() => ({ PositionX: window.scrollX, PositionY: window.scrollY })");
        return result;
    }

    /// <summary>Reloads the page.</summary>
    public async Task ReloadAsync()
    {
        await _page.ReloadAsync();
    }

    /// <summary>Takes a screenshot of the page.</summary>
    /// <param name="format">The screenshot image format.</param>
    /// <param name="quality">The screenshot compression quality.</param>
    /// <returns>The screenshot as a base64-encoded data URI.</returns>
    public async Task<string> TakeScreenshotAsync(ScreenshotFormat format, int quality)
    {
        var screenshot = await _page.ScreenshotAsync(new PageScreenshotOptions
        {
            Type = ToScreenshotType(format),
            Quality = quality,
        });

        return $"data:image/{format.ToString().ToLowerInvariant()};base64,{Convert.ToBase64String(screenshot)}";
    }

    /// <summary>Navigates to the next entry in browser history.</summary>
    public async Task NavigateForwardAsync()
    {
        await _page.GoForwardAsync();
    }

    /// <summary>Navigates to the previous entry in browser history.</summary>
    public async Task NavigateBackAsync()
    {
        await _page.GoBackAsync();
    }

    /// <summary>Closes and disposes the page.</summary>
    public async Task CloseAsync()
    {
        await _page.CloseAsync();
        await _page.DisposeAsync();
    }

    private static ScreenshotType? ToScreenshotType(ScreenshotFormat format)
    {
        return Enum.Parse<ScreenshotType>(format.ToString(), ignoreCase: true);
    }
}
