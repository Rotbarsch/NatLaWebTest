using NatLaWebTest.Core.Contracts.BrowserManagement;

namespace NatLaWebTest.Drivers.Interfaces;

/// <summary>
///     Defines operations for asserting and responding to browser dialogs.
/// </summary>
public interface IBrowserDialogDriver
{
    /// <summary>Waits briefly and asserts that a browser dialog is open.</summary>
    Task AssertExistsAsync();

    /// <summary>Accepts the currently open browser dialog.</summary>
    /// <param name="input">Optional input to submit to a prompt dialog.</param>
    Task AcceptAsync(string? input = null);

    /// <summary>Dismisses the currently open browser dialog.</summary>
    Task DismissAsync();

    /// <summary>Stores the currently open dialog's message in a scenario variable.</summary>
    /// <param name="targetVariableName">The target scenario variable name.</param>
    void StoreMessageAsVariable(string targetVariableName);

    /// <summary>Asserts the type of the currently open browser dialog.</summary>
    /// <param name="dialogType">The expected dialog type.</param>
    void AssertType(BrowserDialogType dialogType);

    /// <summary>Asserts that no browser dialog is currently open.</summary>
    void AssertDoesNotExist();
}