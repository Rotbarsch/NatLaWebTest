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
    ///     Then step: Asserts that an element matching the specified selector is currently focused.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [Then("the element '(.*)' is focused")]
    public async Task AssertElementIsFocused(string elementSelector)
    {
        await htmlElementAssertionDriver.AssertElementIsFocusedAsync(elementSelector);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified selector is not currently focused.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [Then("the element '(.*)' is not focused")]
    public async Task AssertElementIsNotFocused(string elementSelector)
    {
        await htmlElementAssertionDriver.AssertElementIsNotFocusedAsync(elementSelector);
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

    /// <summary>
    ///     Then step: Asserts that an element matching the specified selector has the specified attribute.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="attribute">The attribute name.</param>
    [Then("the element '(.*)' has attribute '(.*)'")]
    public async Task AssertElementHasAttribute(string elementSelector, string attribute)
    {
        await htmlElementAssertionDriver.AssertElementHasAttributeAsync(elementSelector, attribute);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified selector does not have the specified attribute.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="attribute">The attribute name.</param>
    [Then("the element '(.*)' does not have attribute '(.*)'")]
    public async Task AssertElementDoesNotHaveAttribute(string elementSelector, string attribute)
    {
        await htmlElementAssertionDriver.AssertElementDoesNotHaveAttributeAsync(elementSelector, attribute);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified selector has the specified class.
    ///     An element can have multiple classes, and this assertion checks for the presence of the specified class among them.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="className">The class name.</param>
    [Then("the element '(.*)' has class '(.*)'")]
    public async Task AssertElementHasClass(string elementSelector, string className)
    {
        await htmlElementAssertionDriver.AssertElementHasClassAsync(elementSelector, className);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified selector does not have the specified class.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="className">The class name.</param>
    [Then("the element '(.*)' does not have class '(.*)'")]
    public async Task AssertElementDoesNotHaveClass(string elementSelector, string className)
    {
        await htmlElementAssertionDriver.AssertElementDoesNotHaveClassAsync(elementSelector, className);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified selector has the specified inner text.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="innerText">The expected inner text.</param>
    [Then("the element '(.*)' has inner text '(.*)'")]
    [Then("the element '(.*)' has the following inner text:")]
    public async Task AssertElementHasInnerText(string elementSelector, string innerText)
    {
        await htmlElementAssertionDriver.AssertElementHasInnerTextAsync(elementSelector, innerText);
    }

    /// <summary>
    ///     Then step: Asserts that an element matching the specified selector does not have the specified inner text.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="innerText">The inner text that must not match.</param>
    [Then("the element '(.*)' does not have inner text '(.*)'")]
    [Then("the element '(.*)' does not have the following inner text:")]
    public async Task AssertElementDoesNotHaveInnerText(string elementSelector, string innerText)
    {
        await htmlElementAssertionDriver.AssertElementDoesNotHaveInnerTextAsync(elementSelector, innerText);
    }

}