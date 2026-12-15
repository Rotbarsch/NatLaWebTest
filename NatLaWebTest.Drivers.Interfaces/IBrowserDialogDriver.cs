using NatLaWebTest.Core.Contracts.BrowserDialogs;

namespace NatLaWebTest.Drivers.Interfaces;

/// <summary>
///     Defines setup for handling browser dialogs triggered by subsequent actions.
/// </summary>
public interface IBrowserDialogDriver
{
    /// <summary>Configures how the next matching browser dialog is handled.</summary>
    /// <param name="dialogType">The browser dialog type to handle.</param>
    /// <param name="responseType">Whether to accept or dismiss the dialog.</param>
    /// <param name="promptInput">Optional text to submit to a prompt dialog.</param>
    /// <param name="variableName">Optional scenario variable that receives the dialog message.</param>
    void SetupBrowserDialogHandling(BrowserDialogType dialogType, BrowserDialogResponseType responseType, string? promptInput = null, string? variableName = null);
}