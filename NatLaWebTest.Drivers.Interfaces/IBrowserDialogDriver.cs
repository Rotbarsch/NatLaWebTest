using NatLaWebTest.Core.Contracts.BrowserDialogs;

namespace NatLaWebTest.Drivers.Interfaces;

public interface IBrowserDialogDriver
{
    void SetupBrowserDialogHandling(BrowserDialogType dialogType, BrowserDialogResponseType responseType, string? promptInput = null, string? variableName = null);
}