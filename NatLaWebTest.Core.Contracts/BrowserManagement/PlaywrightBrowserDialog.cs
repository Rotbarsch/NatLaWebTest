using Microsoft.Playwright;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

/// <summary>
///     Wraps a Playwright browser dialog.
/// </summary>
/// <param name="dialog">The Playwright dialog to wrap.</param>
public class PlaywrightBrowserDialog(IDialog dialog)
{
    /// <summary>Accepts the browser dialog.</summary>
    /// <param name="input">Optional input to submit to a prompt dialog.</param>
    public async Task AcceptAsync(string? input = null) => await dialog.AcceptAsync(input);

    /// <summary>Dismisses the browser dialog.</summary>
    public async Task DismissAsync() => await dialog.DismissAsync();

    /// <summary>Gets the browser dialog message.</summary>
    public string Message => dialog.Message;

    /// <summary>Gets the browser dialog type.</summary>
    public BrowserDialogType Type => Enum.Parse<BrowserDialogType>(dialog.Type, ignoreCase: true);
}
