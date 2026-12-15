using NatLaWebTest.Core.Contracts.BrowserDialogs;
using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

/// <summary>
///     Step bindings for configuring accept or dismiss behavior for browser dialogs.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="BrowserDialogBindings" /> class.
/// </remarks>
/// <param name="browserDialogDriver">Driver component used to configure browser-dialog handling.</param>
[Binding]
public class BrowserDialogBindings(IBrowserDialogDriver browserDialogDriver)
{
    /// <summary>When step: Configures the next alert dialog to be accepted.</summary>
    [When("an alert dialog appears, accept it")]
    public void AcceptAlertBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Alert, BrowserDialogResponseType.Accept);
    }

    /// <summary>When step: Configures the next alert dialog to be dismissed.</summary>
    [When("an alert dialog appears, dismiss it")]
    public void DismissAlertBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Alert, BrowserDialogResponseType.Dismiss);
    }

    /// <summary>When step: Configures the next confirm dialog to be accepted.</summary>
    [When("a confirm dialog appears, accept it")]
    public void AcceptConfirmBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Confirm, BrowserDialogResponseType.Accept);
    }

    /// <summary>When step: Configures the next confirm dialog to be dismissed.</summary>
    [When("a confirm dialog appears, dismiss it")]
    public void DismissConfirmBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Confirm, BrowserDialogResponseType.Dismiss);
    }

    /// <summary>When step: Configures the next prompt dialog to be accepted without text.</summary>
    [When("a prompt dialog appears, accept it")]
    public void AcceptPromptBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Accept);
    }

    /// <summary>When step: Configures the next prompt dialog to be dismissed.</summary>
    [When("a prompt dialog appears, dismiss it")]
    public void DismissPromptBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Dismiss);
    }

    /// <summary>When step: Configures the next beforeunload dialog to be accepted.</summary>
    [When("a beforeunload dialog appears, accept it")]
    public void AcceptBeforeUnloadBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.BeforeUnload, BrowserDialogResponseType.Accept);
    }

    /// <summary>When step: Configures the next beforeunload dialog to be dismissed.</summary>
    [When("a beforeunload dialog appears, dismiss it")]
    public void DismissBeforeUnloadBrowserDialog()
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.BeforeUnload, BrowserDialogResponseType.Dismiss);
    }

    /// <summary>When step: Stores the next alert dialog message and accepts the dialog.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("an alert dialog appears, store its message in variable '(.*)' and accept it")]
    public void AcceptAlertBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Alert, BrowserDialogResponseType.Accept, variableName: variableName);
    }

    /// <summary>When step: Stores the next alert dialog message and dismisses the dialog.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("an alert dialog appears, store its message in variable '(.*)' and dismiss it")]
    public void DismissAlertBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Alert, BrowserDialogResponseType.Dismiss, variableName: variableName);
    }

    /// <summary>When step: Stores the next confirm dialog message and accepts the dialog.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("a confirm dialog appears, store its message in variable '(.*)' and accept it")]
    public void AcceptConfirmBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Confirm, BrowserDialogResponseType.Accept, variableName: variableName);
    }

    /// <summary>When step: Stores the next confirm dialog message and dismisses the dialog.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("a confirm dialog appears, store its message in variable '(.*)' and dismiss it")]
    public void DismissConfirmBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Confirm, BrowserDialogResponseType.Dismiss, variableName: variableName);
    }

    /// <summary>When step: Stores the next prompt dialog message and accepts the dialog.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("a prompt dialog appears, store its message in variable '(.*)' and accept it")]
    public void AcceptPromptBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Accept, variableName: variableName);
    }

    /// <summary>When step: Stores the next prompt dialog message and dismisses the dialog.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("a prompt dialog appears, store its message in variable '(.*)' and dismiss it")]
    public void DismissPromptBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Dismiss, variableName: variableName);
    }

    /// <summary>When step: Stores the next beforeunload dialog message and accepts the dialog.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("a beforeunload dialog appears, store its message in variable '(.*)' and accept it")]
    public void AcceptBeforeUnloadBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.BeforeUnload, BrowserDialogResponseType.Accept, variableName: variableName);
    }

    /// <summary>When step: Stores the next beforeunload dialog message and dismisses the dialog.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("a beforeunload dialog appears, store its message in variable '(.*)' and dismiss it")]
    public void DismissBeforeUnloadBrowserDialogWithStoredMessage(string variableName)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.BeforeUnload, BrowserDialogResponseType.Dismiss, variableName: variableName);
    }

    /// <summary>When step: Accepts the next prompt dialog with the specified text.</summary>
    /// <param name="promptInput">The text to submit to the prompt.</param>
    [When("a prompt dialog appears, accept it with the following text: '(.*)'")]
    [When("a prompt dialog appears, accept it with the following text:")]
    public void AcceptPromptBrowserDialogWithText(string promptInput)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Accept, promptInput);
    }

    /// <summary>When step: Stores the next prompt dialog message and accepts it with the specified text.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    /// <param name="promptInput">The text to submit to the prompt.</param>
    [When("a prompt dialog appears, store its message in variable '(.*)' and accept it with the following text: '(.*)'")]
    [When("a prompt dialog appears, store its message in variable '(.*)' and accept it with the following text:")]
    public void AcceptPromptBrowserDialogWithStoredMessageAndText(string variableName, string promptInput)
    {
        browserDialogDriver.SetupBrowserDialogHandling(BrowserDialogType.Prompt, BrowserDialogResponseType.Accept, promptInput, variableName);
    }
}
