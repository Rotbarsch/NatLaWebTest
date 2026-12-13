using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

[Binding]
public class BrowserDialogBindings(IBrowserDialogDriver browserDialogDriver)
{
    [When("the browser dialog is accepted")]
    public async Task AcceptBrowserDialog()
    {
        await browserDialogDriver.AcceptAsync();
    }

    [When("the browser dialog is dismissed")]
    public async Task DismissBrowserDialog()
    {
        await browserDialogDriver.DismissAsync();
    }

    [When("the browser dialog is accepted with input '(.*)'")]
    public async Task AcceptBrowserDialogWithInput(string input)
    {
        await browserDialogDriver.AcceptAsync(input);
    }

    [When("the message of the browser dialog is stored in variable '(.*)'")]
    public void StoreBrowserDialogMessage(string variableName)
    {
        browserDialogDriver.StoreMessageAsVariable(variableName);
    }
}