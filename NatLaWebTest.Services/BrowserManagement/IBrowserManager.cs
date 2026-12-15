using Microsoft.Playwright;

namespace NatLaWebTest.Services.BrowserManagement;

public interface IBrowserManager : IAsyncDisposable, IDisposable
{
    Task InitializeAsync();
    Task<IPage> GetInitialPage();
    IPage[] GetOpenPages();
    IBrowserContext BrowserContext { get; }
}