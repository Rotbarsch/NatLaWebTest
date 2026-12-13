using Microsoft.Playwright;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

/// <summary>
///     Wraps a Playwright page and tracks browser-dialog and coordinated-action state.
/// </summary>
public class PlaywrightPage
{
    private readonly IPage _page;
    private PlaywrightBrowserDialog? _currentBrowserDialog;
    private TaskCompletionSource<bool> _nextDialogSource = CreateDialogSource();

    /// <summary>
    ///     Gets or sets the browser action that remains pending while a dialog is open.
    /// </summary>
    public Task? PendingActionTask { get; set; }

    private static TaskCompletionSource<bool> CreateDialogSource() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Gets the currently open browser dialog.</summary>
    /// <exception cref="InvalidOperationException">No browser dialog is currently open.</exception>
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

    /// <summary>Gets whether a browser dialog is currently open.</summary>
    public bool HasOpenBrowserDialog => _currentBrowserDialog is not null;

    /// <summary>
    ///     Initializes a new instance of the <see cref="PlaywrightPage" /> class.
    /// </summary>
    /// <param name="page">The Playwright page to wrap.</param>
    public PlaywrightPage(IPage page)
    {
        _page = page;

        _page.Dialog += (_, dialog) =>
        {
            _currentBrowserDialog = new PlaywrightBrowserDialog(dialog);
            _nextDialogSource.TrySetResult(true);
        };

        _page.DialogClosed += (_, _) =>
        {
            _currentBrowserDialog = null;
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

    /// <summary>Waits for the next browser dialog event, or completes immediately when one is already open.</summary>
    public Task WaitForNextDialogAsync()
    {
        if (_currentBrowserDialog is not null)
        {
            return Task.CompletedTask;
        }

        if (_nextDialogSource.Task.IsCompleted)
        {
            _nextDialogSource = CreateDialogSource();
        }

        return _nextDialogSource.Task;
    }

    /// <summary>Runs a browser action until it completes or a dialog opens.</summary>
    /// <remarks>
    ///     When a dialog opens, the action remains pending so the scenario can handle the dialog in a later step.
    ///     Browser reads and assertions are not coordinated; if they are blocked by a dialog, the scenario cannot
    ///     reach a later dialog-handling step until the dialog is handled.
    /// </remarks>
    /// <param name="action">The asynchronous browser action to run.</param>
    public async Task CoordinateActionAsync(Func<Task> action)
    {
        _nextDialogSource = CreateDialogSource();
        Task actionTask = action();
        PendingActionTask = actionTask;

        Task completedTask = await Task.WhenAny(actionTask, _nextDialogSource.Task);
        if (completedTask == actionTask)
        {
            PendingActionTask = null;
            await actionTask;
        }
    }

    /// <summary>Navigates to a URL, yielding if navigation opens a browser dialog.</summary>
    /// <param name="url">The URL to navigate to.</param>
    public async Task GotoAsync(string url) => await CoordinateActionAsync(() => _page.GotoAsync(url));

    /// <summary>Gets the current page title.</summary>
    /// <returns>The current page title.</returns>
    public async Task<string> TitleAsync() => await _page.TitleAsync();
    /// <summary>Evaluates JavaScript, yielding if it opens a browser dialog.</summary>
    public Task EvaluateAsync(string script) =>
        CoordinateActionAsync(() => _page.EvaluateAsync(script));

    /// <summary>Types keyboard input, yielding if it opens a browser dialog.</summary>
    public Task SendKeyboardTypingAsync(string input) =>
        CoordinateActionAsync(() => _page.Keyboard.TypeAsync(input));

    /// <summary>Presses a key, yielding if it opens a browser dialog.</summary>
    public Task SendKeyAsync(string key) =>
        CoordinateActionAsync(() => _page.Keyboard.PressAsync(key));
}
