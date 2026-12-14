using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.BrowserDialogs;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

/// <summary>
///     Wraps a Playwright browser dialog and exposes its message and type.
/// </summary>
/// <param name="dialog">The Playwright dialog to wrap.</param>
public class PlaywrightBrowserDialog(IDialog dialog)
{
    /// <summary>Gets or sets the browser dialog message.</summary>
    public string Message { get; set; } = dialog.Message;

    /// <summary>Gets the browser dialog type.</summary>
    public BrowserDialogType DialogType { get; } = Enum.Parse<BrowserDialogType>(dialog.Type, ignoreCase: true);

    /// <summary>Accepts the browser dialog.</summary>
    /// <param name="promptText">Optional text to submit to a prompt dialog.</param>
    public async Task AcceptAsync(string? promptText = null)
    {
        await dialog.AcceptAsync(promptText);
    }

    /// <summary>Dismisses the browser dialog.</summary>
    public async Task DismissAsync()
    {
        await dialog.DismissAsync();
    }
}