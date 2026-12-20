using NatLaWebTest.Core.Contracts.BrowserManagement;

namespace NatLaWebTest.Services.Interfaces;

/// <summary>
///     Defines browser lifecycle and page operations for scenario execution.
/// </summary>
public interface IPlaywrightService
{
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

    /// <summary>Gets whether an initialized current page is available.</summary>
    public bool HasCurrentPage { get; }

    /// <summary>
    ///     Gets the current Playwright page.
    /// </summary>
    /// <exception cref="InvalidOperationException">The browser has not been initialized.</exception>
    PlaywrightPage CurrentPage { get; }

    /// <summary>Types text through the browser page's keyboard.</summary>
    /// <param name="input">The text to type.</param>
    Task SendKeyboardTypingInputAsync(string input);

    /// <summary>Presses a key or key combination through the browser page's keyboard.</summary>
    /// <param name="key">The Playwright key name or key combination.</param>
    Task SendKeyAsync(string key);

    /// <summary>Executes JavaScript in the context of the current browser page.</summary>
    /// <param name="script">The JavaScript code to execute.</param>
    Task ExecuteJavaScriptAsync(string script);

    /// <summary>Sets the current page viewport size.</summary>
    /// <param name="width">The viewport width in pixels.</param>
    /// <param name="height">The viewport height in pixels.</param>
    Task SetCurrentPageViewPortAsync(int width, int height);

    /// <summary>Sets the emulated browser context location.</summary>
    /// <param name="latitude">The latitude in degrees.</param>
    /// <param name="longitude">The longitude in degrees.</param>
    Task SetDeviceLocationAsync(float latitude, float longitude);

    /// <summary>Grants browser permissions for an origin.</summary>
    /// <param name="origin">The origin to which the permissions apply.</param>
    /// <param name="requestedPermissions">The Playwright permission names to grant.</param>
    Task SetDevicePermissionsAsync(string origin, IEnumerable<string> requestedPermissions);

    /// <summary>Revokes all granted browser permissions.</summary>
    Task RevokePermissionsAsync();

    /// <summary>Reloads the current page.</summary>
    Task ReloadCurrentPageAsync();

    /// <summary>Closes the current page and selects the first remaining open page.</summary>
    /// <exception cref="InvalidOperationException">The current page is unavailable or is the last open page.</exception>
    Task CloseCurrentPageAsync();

    /// <summary>Switches element locators to the iframe matching the specified locator.</summary>
    /// <param name="frameLocator">The CSS or Playwright locator for the iframe.</param>
    void SwitchToFrame(string frameLocator);

    /// <summary>Switches element locators back to the main page frame.</summary>
    void SwitchToMainFrame();

    /// <summary>Cancels the download with the specified suggested file name.</summary>
    /// <param name="fileName">The suggested file name of the download.</param>
    Task CancelDownloadAsync(string fileName);

    /// <summary>Saves the download with the specified suggested file name.</summary>
    /// <param name="fileName">The suggested file name of the download.</param>
    /// <param name="targetPath">The path where the downloaded file should be saved.</param>
    Task SaveDownloadAsync(string fileName, string targetPath);

    /// <summary>Asserts that a download with the specified suggested file name was initiated.</summary>
    /// <param name="fileName">The suggested file name of the download.</param>
    void AssertDownloadExists(string fileName);

    /// <summary>Takes a screenshot of the current page, if enabled in settings. If disabled, returns empty base64 string.</summary>
    /// <returns>The screenshot as a base64-encoded string.</returns>
    Task<string> TakeScreenshotAsync();

    /// <summary>Navigates to the next entry in browser history.</summary>
    Task NavigateToNextHistoryEntryAsync();

    /// <summary>Navigates to the previous entry in browser history.</summary>
    Task NavigateToPreviousHistoryEntryAsync();
}
