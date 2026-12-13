using Microsoft.Playwright;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

public class PlaywrightBrowserDialog(IDialog dialog)
{
    public async Task AcceptAsync(string? input = null) => await dialog.AcceptAsync(input);
    public async Task DismissAsync() => await dialog.DismissAsync();
    public string Message => dialog.Message;
    public BrowserDialogType Type => Enum.Parse<BrowserDialogType>(dialog.Type, ignoreCase: true);
}