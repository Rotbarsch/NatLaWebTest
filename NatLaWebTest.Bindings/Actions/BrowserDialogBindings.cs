using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

/// <summary>Step bindings for accepting, dismissing, and inspecting browser dialogs.</summary>
/// <remarks>
///     Dialog-triggering coordinated actions yield so these steps can handle the open dialog. A browser read or
///     assertion blocked by a dialog cannot complete to reach a subsequent handling step.
/// </remarks>
[Binding]
public class BrowserDialogBindings(IBrowserDialogDriver browserDialogDriver)
{
    /// <summary>Accepts the currently open browser dialog.</summary>
    [When("the browser dialog is accepted")]
    public async Task AcceptBrowserDialog()
    {
        await browserDialogDriver.AcceptAsync();
    }

    /// <summary>Dismisses the currently open browser dialog.</summary>
    [When("the browser dialog is dismissed")]
    public async Task DismissBrowserDialog()
    {
        await browserDialogDriver.DismissAsync();
    }

    /// <summary>Accepts the currently open prompt dialog with the specified input.</summary>
    /// <param name="input">The value to submit to the prompt.</param>
    [When("the browser dialog is accepted with input '(.*)'")]
    public async Task AcceptBrowserDialogWithInput(string input)
    {
        await browserDialogDriver.AcceptAsync(input);
    }

    /// <summary>Stores the currently open dialog's message in a scenario variable.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the message of the browser dialog is stored in variable '(.*)'")]
    public void StoreBrowserDialogMessage(string variableName)
    {
        browserDialogDriver.StoreMessageAsVariable(variableName);
    }
}