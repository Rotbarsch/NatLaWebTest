using Microsoft.Playwright;

namespace NatLaWebTest.Services.BrowserManagement;

/// <summary>
///     Defines initialization and page access for a managed Playwright browser.
/// </summary>
public interface IBrowserManager : IAsyncDisposable, IDisposable
{
    /// <summary>Initializes Playwright, the browser, and the browser context.</summary>
    Task InitializeAsync();

    /// <summary>Gets the initial page for scenario execution.</summary>
    /// <returns>The existing or newly created initial page.</returns>
    Task<IPage> GetInitialPage();

    /// <summary>Gets the currently open browser pages.</summary>
    /// <returns>The open, non-closed browser pages.</returns>
    IPage[] GetOpenPages();

    /// <summary>Gets the initialized browser context.</summary>
    IBrowserContext BrowserContext { get; }
}