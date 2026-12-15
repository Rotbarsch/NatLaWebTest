using NatLaWebTest.Core.Contracts.BrowserDialogs;
using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;
using NUnit.Framework;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace NatLaWebTest.Drivers;

/// <summary>
///     Configures browser-dialog handling for Playwright page actions.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="BrowserDialogDriver" /> class.
/// </remarks>
/// <param name="playwrightService">Service used to access the current browser page.</param>
/// <param name="variableService">Service used to store scenario variables.</param>
public class BrowserDialogDriver(IPlaywrightService playwrightService, IVariableService variableService) : IBrowserDialogDriver
{
    /// <inheritdoc />
    public void SetupBrowserDialogHandling(BrowserDialogType dialogType, BrowserDialogResponseType responseType,
        string? promptInput = null, string? variableName = null)
    {
        playwrightService.CurrentPage.DialogAction = async (dialog) =>
        {
            var isExpectedDialog = dialog.DialogType == dialogType;
            if (isExpectedDialog && !string.IsNullOrEmpty(variableName))
            {
                variableService.SetVariable(variableName, dialog.Message);
            }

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
        };
    }
}