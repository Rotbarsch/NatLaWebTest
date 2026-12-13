using NatLaWebTest.Core.Contracts.BrowserManagement;
using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;
using NUnit.Framework;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace NatLaWebTest.Drivers;

public class BrowserDialogDriver(IPlaywrightService playwrightService, IVariableService variableService) : IBrowserDialogDriver
{
    /// <summary>Waits briefly for a browser dialog, then asserts that one is open.</summary>
    public async Task AssertExistsAsync()
    {
        Task dialogTask = playwrightService.CurrentPage.WaitForNextDialogAsync();
        Task timeoutTask = Task.Delay(TimeSpan.FromSeconds(5));
        await Task.WhenAny(dialogTask, timeoutTask);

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

    /// <summary>Accepts the current dialog and waits for its triggering coordinated action to finish.</summary>
    /// <param name="input">Optional input to submit to a prompt dialog.</param>
    public async Task AcceptAsync(string? input = null)
    {
        await playwrightService.CurrentPage.CurrentBrowserDialog.AcceptAsync(input);
        await CompletePendingActionAsync();
    }

    /// <summary>Dismisses the current dialog and waits for its triggering coordinated action to finish.</summary>
    public async Task DismissAsync()
    {
        await playwrightService.CurrentPage.CurrentBrowserDialog.DismissAsync();
        await CompletePendingActionAsync();
    }

    private async Task CompletePendingActionAsync()
    {
        var pendingAction = playwrightService.CurrentPage.PendingActionTask;
        if (pendingAction is null)
        {
            return;
        }

        await pendingAction;
        playwrightService.CurrentPage.PendingActionTask = null;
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