using Microsoft.Playwright;

namespace NatLaWebTest.Services.Interfaces;

/// <summary>
///     Defines locator operations for HTML elements on the current page.
/// </summary>
public interface IHtmlElementLocatorService
{
    /// <summary>
    ///     Gets a Playwright locator for the specified selector.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="checkSingleElement">Whether to throw an assertion exception when the selector matches no elements.</param>
    /// <returns>The Playwright locator for matching elements.</returns>
    Task<ILocator> GetElementLocatorAsync(string elementSelector, bool checkSingleElement = true);
}
