using NatLaWebTest.Core.Contracts.HtmlElementState;
using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

/// <summary>
///     Step bindings for retrieving HTML element state and storing it in scenario variables.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="ElementStateBindings" /> class.
/// </remarks>
/// <param name="htmlElementStateDriver">Driver component used to retrieve element state.</param>
[Binding]
public class ElementStateBindings(IHtmlElementStateDriver htmlElementStateDriver)
{
    /// <summary>
    ///     When step: Stores the inner text of the specified element in a scenario variable.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the inner text of element '(.*)' is stored in variable '(.*)'")]
    public async Task GetInnerText(string elementSelector, string variableName)
    {
        await htmlElementStateDriver.StoreInnerTextAsync(elementSelector, variableName);
    }

    /// <summary>
    ///     When step: Stores the inner HTML of the specified element in a scenario variable.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the inner HTML of element '(.*)' is stored in variable '(.*)'")]
    public async Task GetInnerHtml(string elementSelector, string variableName)
    {
        await htmlElementStateDriver.StoreInnerHtmlAsync(elementSelector, variableName);
    }

    /// <summary>When step: Stores the rounded horizontal position of an element in a scenario variable.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the X Position of element '(.*)' is stored in variable '(.*)'")]
    public async Task StoreElementPositionX(string elementSelector, string variableName)
    {
        await htmlElementStateDriver.StoreElementBoundingBoxPropertyAsync(ElementBoundingBoxProperty.PositionX, elementSelector, variableName);
    }

    /// <summary>When step: Stores the rounded vertical position of an element in a scenario variable.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the Y Position of element '(.*)' is stored in variable '(.*)'")]
    public async Task StoreElementPositionY(string elementSelector, string variableName)
    {
        await htmlElementStateDriver.StoreElementBoundingBoxPropertyAsync(ElementBoundingBoxProperty.PositionY, elementSelector, variableName);
    }

    /// <summary>When step: Stores the rounded width of an element in a scenario variable.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the width of element '(.*)' is stored in variable '(.*)'")]
    public async Task StoreElementWidth(string elementSelector, string variableName)
    {
        await htmlElementStateDriver.StoreElementBoundingBoxPropertyAsync(ElementBoundingBoxProperty.Width, elementSelector, variableName);
    }

    /// <summary>When step: Stores the rounded height of an element in a scenario variable.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the height of element '(.*)' is stored in variable '(.*)'")]
    public async Task StoreElementHeight(string elementSelector, string variableName)
    {
        await htmlElementStateDriver.StoreElementBoundingBoxPropertyAsync(ElementBoundingBoxProperty.Height, elementSelector, variableName);
    }

    /// <summary>
    ///     When step: Stores an attribute value of the specified element in a scenario variable.
    /// </summary>
    /// <param name="attributeName">The name of the attribute to read.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the value of attribute '(.*)' of element '(.*)' is stored in variable '(.*)'")]
    public async Task GetAttributeValue(string attributeName, string elementSelector, string variableName)
    {
        await htmlElementStateDriver.StoreAttributeValueAsync(attributeName, elementSelector, variableName);
    }

    /// <summary>
    ///     When step: Stores the computed CSS value of the specified element in a scenario variable.
    /// </summary>
    /// <param name="cssRule">The CSS property name to read.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the value of CSS rule '(.*)' of element '(.*)' is stored in variable '(.*)'")]
    public async Task GetCssValue(string cssRule, string elementSelector, string variableName)
    {
        await htmlElementStateDriver.StoreComputedCssValueAsync(cssRule, elementSelector, variableName);
    }

    /// <summary>
    ///     When step: Stores the current input value of the specified element in a scenario variable.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the value of input element '(.*)' is stored in variable '(.*)'")]
    public async Task GetInputValue(string elementSelector, string variableName)
    {
        await htmlElementStateDriver.StoreInputValueAsync(elementSelector, variableName);
    }

    /// <summary>
    ///     When step: Stores the class attribute of the specified element in a scenario variable.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the classes of element '(.*)' are stored in variable '(.*)'")]
    public async Task GetClassValue(string elementSelector, string variableName)
    {
        await htmlElementStateDriver.StoreClassAsync(elementSelector, variableName);
    }

}