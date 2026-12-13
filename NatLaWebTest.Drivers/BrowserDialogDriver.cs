using NatLaWebTest.Core.Contracts.BrowserManagement;
using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;
using NUnit.Framework;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace NatLaWebTest.Drivers;

public class BrowserDialogDriver(IPlaywrightService playwrightService, IVariableService variableService) : IBrowserDialogDriver
{
    public void AssertExists()
    {
        if (!playwrightService.CurrentPage.HasOpenBrowserDialog)
        {
            throw new AssertionException("No open browser dialog found.");
        }
    }

    public void AssertDoesNotExist()
    {
        if (playwrightService.CurrentPage.HasOpenBrowserDialog)
        {
            throw new AssertionException("An open browser dialog was found.");
        }
    }

    public async Task AcceptAsync(string? input = null)
    {
        await playwrightService.CurrentPage.CurrentBrowserDialog.AcceptAsync(input);
    }

    public async Task DismissAsync()
    {
        await playwrightService.CurrentPage.CurrentBrowserDialog.DismissAsync();
    }

    public void StoreMessageAsVariable(string targetVariableName)
    {
        var msg = playwrightService.CurrentPage.CurrentBrowserDialog.Message;
        variableService.SetVariable(targetVariableName, msg);
    }

    public void AssertType(BrowserDialogType dialogType)
    {
        var actualDialogType = playwrightService.CurrentPage.CurrentBrowserDialog.Type;
        if (dialogType != actualDialogType)
        {
            throw new AssertionException($"Expected dialog type {dialogType} but got {actualDialogType}");
        }
    }
}