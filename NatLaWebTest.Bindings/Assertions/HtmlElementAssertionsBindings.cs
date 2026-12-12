using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Assertions;

/// <summary>
///     Step bindings for asserting the presence and state of HTML elements on the current page.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="HtmlElementAssertionsBindings" /> class.
/// </remarks>
/// <param name="htmlElementAssertionDriver">Driver component used to inspect HTML elements.</param>
[Binding]
public class HtmlElementAssertionsBindings(IHtmlElementAssertionDriver htmlElementAssertionDriver)
{
    /// <summary>
    ///     Then step: Asserts that at least one element matching the specified CSS or Playwright locator selector exists.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [Then("the element '(.*)' exists")]
    public async Task AssertElementExists(string elementSelector)
    {
        await htmlElementAssertionDriver.AssertElementExistsAsync(elementSelector);
    }

    /// <summary>
    ///     Then step: Asserts that no element matching the specified CSS or Playwright locator selector exists.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [Then("the element '(.*)' does not exist")]
    public async Task AssertElementDoesNotExist(string elementSelector)
    {
        await htmlElementAssertionDriver.AssertElementDoesNotExistAsync(elementSelector);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified CSS or Playwright locator selector is visible.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [Then("the element '(.*)' is visible")]
    public async Task AssertElementIsVisible(string elementSelector)
    {
        await htmlElementAssertionDriver.AssertElementIsVisibleAsync(elementSelector);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified CSS or Playwright locator selector is not visible.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [Then("the element '(.*)' is not visible")]
    public async Task AssertElementIsNotVisible(string elementSelector)
    {
        await htmlElementAssertionDriver.AssertElementIsNotVisibleAsync(elementSelector);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified CSS or Playwright locator selector is checked.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [Then("the element '(.*)' is checked")]
    public async Task AssertElementIsChecked(string elementSelector)
    {
        await htmlElementAssertionDriver.AssertElementIsCheckedAsync(elementSelector);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified CSS or Playwright locator selector is not checked.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [Then("the element '(.*)' is not checked")]
    public async Task AssertElementIsNotChecked(string elementSelector)
    {
        await htmlElementAssertionDriver.AssertElementIsNotCheckedAsync(elementSelector);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified CSS or Playwright locator selector is enabled.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [Then("the element '(.*)' is enabled")]
    public async Task AssertElementIsEnabled(string elementSelector)
    {
        await htmlElementAssertionDriver.AssertElementIsEnabledAsync(elementSelector);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified CSS or Playwright locator selector is not enabled.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [Then("the element '(.*)' is not enabled")]
    public async Task AssertElementIsNotEnabled(string elementSelector)
    {
        await htmlElementAssertionDriver.AssertElementIsNotEnabledAsync(elementSelector);
    }
}