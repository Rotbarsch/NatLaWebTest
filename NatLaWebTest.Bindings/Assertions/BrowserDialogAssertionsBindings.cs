using NatLaWebTest.Core.Contracts.BrowserManagement;
using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Assertions;

/// <summary>Assertion bindings for browser dialog presence and type.</summary>
/// <remarks>
///     The open-dialog assertion waits briefly for a dialog event, including timer-triggered dialogs. Browser reads
///     and assertions blocked by an open dialog cannot complete to reach later dialog-handling steps.
/// </remarks>
[Binding]
public class BrowserDialogAssertionsBindings(IBrowserDialogDriver browserDialogDriver)
{
    /// <summary>Asserts that a browser dialog opens, waiting briefly for the dialog event.</summary>
    [Then("a browser dialog opened")]
    public async Task AssertBrowserDialogOpened()
    {
        await browserDialogDriver.AssertExistsAsync();
    }

    /// <summary>Asserts that no browser dialog is currently open.</summary>
    [Then("no browser dialog opened")]
    public void AssertNoBrowserDialogOpened()
    {
        browserDialogDriver.AssertDoesNotExist();
    }

    /// <summary>Asserts the type of the currently open browser dialog.</summary>
    /// <param name="dialogType">The expected dialog type.</param>
    [Then("the browser dialog is of type '(.*)'")]
    public void AssertBrowserDialogType(BrowserDialogType dialogType)
    {
        browserDialogDriver.AssertType(dialogType);
    }
}