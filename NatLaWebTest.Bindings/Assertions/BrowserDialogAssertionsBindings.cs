using NatLaWebTest.Core.Contracts.BrowserManagement;
using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Assertions;

[Binding]
public class BrowserDialogAssertionsBindings(IBrowserDialogDriver browserDialogDriver)
{
    [Then("a browser dialog opened")]
    public void AssertBrowserDialogOpened()
    {
        browserDialogDriver.AssertExists();
    }

    [Then("no browser dialog opened")]
    public void AssertNoBrowserDialogOpened()
    {
        browserDialogDriver.AssertDoesNotExist();
    }

    [Then("the browser dialog is of type '(.*)'")]
    public void AssertBrowserDialogType(BrowserDialogType dialogType)
    {
        browserDialogDriver.AssertType(dialogType);
    }
}