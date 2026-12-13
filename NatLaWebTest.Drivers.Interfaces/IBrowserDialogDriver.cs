using NatLaWebTest.Core.Contracts.BrowserManagement;

namespace NatLaWebTest.Drivers.Interfaces;

public interface IBrowserDialogDriver
{
    Task AssertExistsAsync();
    Task AcceptAsync(string? input = null);
    Task DismissAsync();
    void StoreMessageAsVariable(string targetVariableName);
    void AssertType(BrowserDialogType dialogType);
    void AssertDoesNotExist();
}