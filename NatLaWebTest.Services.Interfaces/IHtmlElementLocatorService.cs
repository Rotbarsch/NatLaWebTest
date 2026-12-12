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
    /// <returns>The Playwright locator for matching elements.</returns>
    ILocator GetElementLocator(string elementSelector);
}
