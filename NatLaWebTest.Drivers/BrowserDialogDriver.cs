using NatLaWebTest.Core.Contracts.BrowserDialogs;
using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;
using NUnit.Framework;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace NatLaWebTest.Drivers;

public class BrowserDialogDriver(IPlaywrightService playwrightService, IVariableService variableService) : IBrowserDialogDriver
{
    public void SetupBrowserDialogHandling(BrowserDialogType dialogType, BrowserDialogResponseType responseType,
        string? promptInput = null, string? variableName = null)
    {
        playwrightService.CurrentPage.DialogAction = async (dialog) =>
        {
            // Make sure the dialog is handled; no matter what happens, we want to accept or dismiss it to avoid blocking the test.
            switch (responseType)
            {
                case BrowserDialogResponseType.Accept:
                    await dialog.AcceptAsync(promptInput);
                    break;
                case BrowserDialogResponseType.Dismiss:
                    await dialog.DismissAsync();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(responseType), responseType, null);
            }

            Assert.That(dialog.DialogType, Is.EqualTo(dialogType), $"Expected BrowseDialog to be {dialogType}, but was {dialog.DialogType}.");

            if (!string.IsNullOrEmpty(variableName))
            {
                variableService.SetVariable(variableName, dialog.Message);
            }
        };
    }
}