using Microsoft.Playwright;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

public class PlaywrightPage
{
    private readonly IPage _page;
    private PlaywrightBrowserDialog? _currentBrowserDialog;
    private TaskCompletionSource<bool> _nextDialogSource = CreateDialogSource();

    public Task? PendingActionTask { get; set; }

    private static TaskCompletionSource<bool> CreateDialogSource() =>
        new(TaskCreationOptions.RunContinuationsAsynchronously);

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
            _nextDialogSource.TrySetResult(true);
        };

        _page.DialogClosed += (_, _) =>
        {
            _currentBrowserDialog = null;
        };
    }

    public string Url => _page.Url;
    public IKeyboard Keyboard => _page.Keyboard;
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
    public async Task GotoAsync(string url) => await CoordinateActionAsync(() => _page.GotoAsync(url));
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
