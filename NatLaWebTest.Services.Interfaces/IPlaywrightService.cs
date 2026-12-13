using NatLaWebTest.Core.Contracts.BrowserManagement;

namespace NatLaWebTest.Services.Interfaces;

/// <summary>
///     Defines browser lifecycle and page operations for scenario execution.
/// </summary>
public interface IPlaywrightService
{
    /// <summary>
    ///     Gets the current Playwright page. Throws when the browser is not initialized.
    /// </summary>
    PlaywrightPage CurrentPage { get; }

    /// <summary>
    ///     Initializes Playwright and creates a configured browser and page.
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    ///     Navigates the current page to the specified URL.
    /// </summary>
    /// <param name="url">The URL to navigate to.</param>
    Task NavigateToAsync(string url);

    /// <summary>
    ///     Switches the current page to the open page with the specified title.
    /// </summary>
    /// <param name="title">The exact title of the page to select.</param>
    Task SwitchToPageAsync(string title);

    /// <summary>
    ///     Switches the current page to the open page at the specified zero-based index.
    /// </summary>
    /// <param name="index">The zero-based index of the page to select.</param>
    Task SwitchToPageAsync(int index);

    /// <summary>
    ///     Gets the URL of the current page.
    /// </summary>
    /// <returns>The current page URL.</returns>
    string GetCurrentUrl();

    /// <summary>
    ///     Gets the title of the current page.
    /// </summary>
    /// <returns>The current page title.</returns>
    Task<string> GetPageTitleAsync();

    /// <summary>Types text through the browser page's keyboard.</summary>
    /// <param name="input">The text to type.</param>
    Task SendKeyboardTypingInputAsync(string input);

    /// <summary>Presses a key or key combination through the browser page's keyboard.</summary>
    /// <param name="key">The Playwright key name or key combination.</param>
    Task SendKeyAsync(string key);

    /// <summary>Executes JavaScript in the context of the current browser page.</summary>
    /// <param name="script">The JavaScript code to execute.</param>
    Task ExecuteJavaScriptAsync(string script);
}
