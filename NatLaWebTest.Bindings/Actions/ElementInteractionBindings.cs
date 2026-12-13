using NatLaWebTest.Core.Contracts.MouseClickAction;
using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

/// <summary>
///     Step bindings for interacting with HTML elements.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="ElementInteractionBindings" /> class.
/// </remarks>
/// <param name="htmlElementActionDriver">Driver component used to interact with HTML elements.</param>
[Binding]
public class ElementInteractionBindings(IHtmlElementActionDriver htmlElementActionDriver)
{
    /// <summary>
    ///     When step: Clicks the specified element using an action written as optional modifier keys, an optional
    ///     mouse button, and either CLICKED or DOUBLE CLICKED. Modifiers are ALT, SHIFT, and CTRL; the button is
    ///     LEFT, MIDDLE, or RIGHT and defaults to LEFT when omitted. For example: <c>ALT + SHIFT + RIGHT DOUBLE CLICKED</c>.
    ///     Syntax is case-insensitive.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="click">The mouse button, modifiers, and click type to use.</param>
    [When("the element '(.*)' is '(.*)'")]
    public async Task ClickElement(string elementSelector, MouseClick click)
    {
        await htmlElementActionDriver.ClickElement(elementSelector, click);
    }

}