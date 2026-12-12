namespace NatLaWebTest.Drivers.Interfaces;

/// <summary>
///     Defines assertions for the presence and state of HTML elements on the current page.
/// </summary>
public interface IHtmlElementAssertionDriver
{
    /// <summary>Asserts that at least one element matching the selector exists.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task AssertElementExistsAsync(string elementSelector);

    /// <summary>Asserts that no element matching the selector exists.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task AssertElementDoesNotExistAsync(string elementSelector);

    /// <summary>Asserts that an element matching the selector is visible.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task AssertElementIsVisibleAsync(string elementSelector);

    /// <summary>Asserts that an element matching the selector is not visible.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task AssertElementIsNotVisibleAsync(string elementSelector);

    /// <summary>Asserts that an element matching the selector is checked.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task AssertElementIsCheckedAsync(string elementSelector);

    /// <summary>Asserts that an element matching the selector is not checked.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task AssertElementIsNotCheckedAsync(string elementSelector);

    /// <summary>Asserts that an element matching the selector is enabled.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task AssertElementIsEnabledAsync(string elementSelector);

    /// <summary>Asserts that an element matching the selector is not enabled.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task AssertElementIsNotEnabledAsync(string elementSelector);
}
