namespace NatLaWebTest.Drivers.Interfaces;

/// <summary>
///     Defines high-level browser operations available to Reqnroll step bindings.
/// </summary>
public interface IPlaywrightDriver
{
    /// <summary>
    ///     Initializes the browser for the current scenario.
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    ///     Navigates the current page to the specified URL.
    /// </summary>
    /// <param name="url">The URL to navigate to.</param>
    Task NavigateToAsync(string url);

    /// <summary>
    ///     Switches to the open page with the specified exact title.
    /// </summary>
    /// <param name="title">The exact title of the page to select.</param>
    Task SwitchToPageAsync(string title);

    /// <summary>
    ///     Switches to the open page at the specified zero-based index.
    /// </summary>
    /// <param name="index">The zero-based index of the page to select.</param>
    Task SwitchToPageAsync(int index);

    /// <summary>
    ///     Stores the URL of the current page in a scenario variable.
    /// </summary>
    /// <param name="variableName">The target scenario variable name.</param>
    void StoreCurrentUrl(string variableName);

    /// <summary>
    ///     Retrieves the current page title and stores it in a scenario variable.
    /// </summary>
    /// <param name="variableName">The name of the variable in which to store the page title.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task StorePageTitleAsync(string variableName);

    /// <summary>Types text through the browser's keyboard.</summary>
    /// <param name="input">The text to type.</param>
    Task SendKeyboardTypingInputAsync(string input);

    /// <summary>Presses a key or key combination through the browser's keyboard.</summary>
    /// <param name="key">The Playwright key name or key combination.</param>
    Task SendKeyAsync(string key);

    /// <summary>Executes JavaScript in the current browser page.</summary>
    /// <param name="script">The JavaScript code to execute.</param>
    Task ExecuteJavaScriptAsync(string script);

    /// <summary>Sets the current page viewport size.</summary>
    /// <param name="width">The viewport width in pixels.</param>
    /// <param name="height">The viewport height in pixels.</param>
    Task SetViewPortAsync(int width, int height);

    /// <summary>Sets the emulated device location.</summary>
    /// <param name="latitude">The latitude in degrees.</param>
    /// <param name="longitude">The longitude in degrees.</param>
    Task SetLocationAsync(float latitude, float longitude);

    /// <summary>Grants browser permissions for an origin.</summary>
    /// <param name="origin">The origin to which the permissions apply.</param>
    /// <param name="requestedPermissions">The Playwright permission names to grant.</param>
    Task SetPermissionsAsync(string origin, IEnumerable<string> requestedPermissions);

    /// <summary>Revokes all granted browser permissions.</summary>
    Task RevokePermissionsAsync();

    /// <summary>Stores the current page viewport height in a scenario variable.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    void StorePageHeight(string variableName);

    /// <summary>Stores the current page viewport width in a scenario variable.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    void StorePageWidth(string variableName);

    /// <summary>Scrolls the page to the specified coordinates.</summary>
    /// <param name="scrollX">The horizontal scroll offset in pixels.</param>
    /// <param name="scrollY">The vertical scroll offset in pixels.</param>
    Task ScrollToCoordinatesAsync(double scrollX, double scrollY);

    /// <summary>Scrolls the page by the specified horizontal and vertical distances.</summary>
    /// <param name="scrollX">The horizontal distance in pixels.</param>
    /// <param name="scrollY">The vertical distance in pixels.</param>
    Task ScrollByAsync(int scrollX, int scrollY);

    /// <summary>Stores the current horizontal scroll offset in a scenario variable.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    Task StoreHorizontalScrollPositionAsync(string variableName);

    /// <summary>Stores the current vertical scroll offset in a scenario variable.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    Task StoreVerticalScrollPositionAsync(string variableName);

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

    /// <summary>Navigates to the next entry in browser history.</summary>
    Task NavigateToNextHistoryEntryAsync();

    /// <summary>Navigates to the previous entry in browser history.</summary>
    Task NavigateToPreviousHistoryEntryAsync();
}