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

    /// <summary>Asserts that an element matching the selector has the specified attribute.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="attribute">The attribute name.</param>
    Task AssertElementHasAttributeAsync(string elementSelector, string attribute);

    /// <summary>Asserts that an element matching the selector does not have the specified attribute.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="attribute">The attribute name.</param>
    Task AssertElementDoesNotHaveAttributeAsync(string elementSelector, string attribute);

    /// <summary>Asserts that an element matching the selector has the specified class.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="className">The class name.</param>
    Task AssertElementHasClassAsync(string elementSelector, string className);

    /// <summary>Asserts that an element matching the selector does not have the specified class.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="className">The class name.</param>
    Task AssertElementDoesNotHaveClassAsync(string elementSelector, string className);

    /// <summary>Asserts that an element matching the selector has the specified inner text.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="innerText">The expected inner text.</param>
    Task AssertElementHasInnerTextAsync(string elementSelector, string innerText);

    /// <summary>Asserts that an element matching the selector does not have the specified inner text.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="innerText">The inner text that must not match.</param>
    Task AssertElementDoesNotHaveInnerTextAsync(string elementSelector, string innerText);

    /// <summary>Asserts that an element matching the selector is currently focused.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task AssertElementIsFocusedAsync(string elementSelector);

    /// <summary>Asserts that an element matching the selector is not currently focused.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task AssertElementIsNotFocusedAsync(string elementSelector);
}
