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
    ///     Stores the URL of the current page in a scenario variable.
    /// </summary>
    /// <param name="variableName">The target scenario variable name.</param>
    void StoreCurrentUrl(string variableName);

    /// <summary>
    ///     Retrieves the current page title and stores it in a scenario variable.
    /// </summary>
    /// <param name="variableName">The name of the variable in which to store the page title.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task StorePageTitle(string variableName);

    /// <summary>Types text through the browser's keyboard.</summary>
    /// <param name="input">The text to type.</param>
    Task SendKeyboardTypingInputAsync(string input);

    /// <summary>Presses a key or key combination through the browser's keyboard.</summary>
    /// <param name="key">The Playwright key name or key combination.</param>
    Task SendKeyAsync(string key);

    /// <summary>Executes JavaScript in the current browser page.</summary>
    /// <param name="script">The JavaScript code to execute.</param>
    Task ExecuteJavaScriptAsync(string script);
}