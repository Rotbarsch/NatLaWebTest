namespace NatLaWebTest.Core.Contracts.BrowserManagement;

/// <summary>
///     Identifies the type of a browser dialog.
/// </summary>
public enum BrowserDialogType
{
    /// <summary>An alert dialog.</summary>
    Alert = 0,

    /// <summary>A prompt dialog that accepts text input.</summary>
    Prompt = 1,

    /// <summary>A confirmation dialog.</summary>
    Confirm = 2,

    /// <summary>A dialog requesting confirmation before leaving a page.</summary>
    BeforeUnload = 3
}
