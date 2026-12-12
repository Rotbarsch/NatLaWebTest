using Microsoft.Playwright;
using NatLaWebTest.Services.Interfaces;

namespace NatLaWebTest.Services;

/// <summary>
///     Provides Playwright locators for HTML elements on the current page.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="HtmlElementLocatorService" /> class.
/// </remarks>
/// <param name="playwrightService">Service used to access the current browser page.</param>
public class HtmlElementLocatorService(IPlaywrightService playwrightService) : IHtmlElementLocatorService
{
    /// <inheritdoc />
    public ILocator GetElementLocator(string elementSelector)
    {
        return playwrightService.CurrentPage.Locator(elementSelector);
    }
}