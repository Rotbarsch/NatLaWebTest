using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.BrowserDialogs;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

public class PlaywrightBrowserDialog(IDialog dialog)
{
    public string Message { get; set; } = dialog.Message;
    public BrowserDialogType DialogType { get; } = Enum.Parse<BrowserDialogType>(dialog.Type, ignoreCase: true);

    public async Task AcceptAsync(string? promptText = null)
    {
        await dialog.AcceptAsync(promptText);
    }

    public async Task DismissAsync()
    {
        await dialog.DismissAsync();
    }
}