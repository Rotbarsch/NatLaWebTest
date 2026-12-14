using NatLaWebTest.Core.Contracts.BrowserDialogs;
using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

[Binding]
public class BrowserDialogBindings(IBrowserDialogDriver browserDialogDriver)
{
    [When("an alert dialog appears, accept it")]
    public void AcceptAlertBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Alert, BrowserDialogResponseType.Accept);
    }

    [When("an alert dialog appears, dismiss it")]
    public void DismissAlertBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Alert, BrowserDialogResponseType.Dismiss);
    }

    [When("a confirm dialog appears, accept it")]
    public void AcceptConfirmBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Confirm, BrowserDialogResponseType.Accept);
    }

    [When("a confirm dialog appears, dismiss it")]
    public void DismissConfirmBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Confirm, BrowserDialogResponseType.Dismiss);
    }

    [When("a prompt dialog appears, accept it")]
    public void AcceptPromptBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Accept);
    }

    [When("a prompt dialog appears, dismiss it")]
    public void DismissPromptBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Dismiss);
    }

    [When("a beforeunload dialog appears, accept it")]
    public void AcceptBeforeUnloadBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.BeforeUnload, BrowserDialogResponseType.Accept);
    }

    [When("a beforeunload dialog appears, dismiss it")]
    public void DismissBeforeUnloadBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.BeforeUnload, BrowserDialogResponseType.Dismiss);
    }

    [When("an alert dialog appears, store its message in variable '(.*)' and accept it")]
    public void AcceptAlertBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Alert, BrowserDialogResponseType.Accept, variableName: variableName);
    }

    [When("an alert dialog appears, store its message in variable '(.*)' and dismiss it")]
    public void DismissAlertBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Alert, BrowserDialogResponseType.Dismiss, variableName: variableName);
    }

    [When("a confirm dialog appears, store its message in variable '(.*)' and accept it")]
    public void AcceptConfirmBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Confirm, BrowserDialogResponseType.Accept, variableName: variableName);
    }

    [When("a confirm dialog appears, store its message in variable '(.*)' and dismiss it")]
    public void DismissConfirmBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Confirm, BrowserDialogResponseType.Dismiss, variableName: variableName);
    }

    [When("a prompt dialog appears, store its message in variable '(.*)' and accept it")]
    public void AcceptPromptBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Accept, variableName: variableName);
    }

    [When("a prompt dialog appears, store its message in variable '(.*)' and dismiss it")]
    public void DismissPromptBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Dismiss, variableName: variableName);
    }

    [When("a beforeunload dialog appears, store its message in variable '(.*)' and accept it")]
    public void AcceptBeforeUnloadBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.BeforeUnload, BrowserDialogResponseType.Accept, variableName: variableName);
    }

    [When("a beforeunload dialog appears, store its message in variable '(.*)' and dismiss it")]
    public void DismissBeforeUnloadBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.BeforeUnload, BrowserDialogResponseType.Dismiss, variableName: variableName);
    }

    [When("a prompt dialog appears, accept it with the following text: '(.*)'")]
    [When("a prompt dialog appears, accept it with the following text:")]
    public void AcceptPromptBrowserDialogWithText(string promptInput)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Accept, promptInput);
    }

    [When("a prompt dialog appears, store its message in variable '(.*)' and accept it with the following text: '(.*)'")]
    public void AcceptPromptBrowserDialogWithStoredMessageAndText(string variableName, string promptInput)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Accept, promptInput, variableName);
    }
}
