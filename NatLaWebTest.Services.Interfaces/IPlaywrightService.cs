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
    ///     Gets the URL of the current page.
    /// </summary>
    /// <returns>The current page URL.</returns>
    string GetCurrentUrl();
}
