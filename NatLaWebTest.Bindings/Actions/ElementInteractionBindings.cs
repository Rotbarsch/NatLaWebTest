using NatLaWebTest.Core.Contracts.HtmlElementState;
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
    /// <summary>When step: Moves keyboard focus to the specified element.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [When("the element '(.*)' is focused")]
    public async Task FocusElement(string elementSelector)
    {
        await htmlElementActionDriver.FocusElementAsync(elementSelector);
    }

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
        await htmlElementActionDriver.ClickElementAsync(elementSelector, click);
    }

    /// <summary>When step: Clicks the specified element while holding the mouse button for the requested duration.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="click">The mouse button, modifiers, and click type to use.</param>
    /// <param name="milliseconds">The click duration in milliseconds.</param>
    [When("the element '(.*)' is '(.*)' and held for '(.*)' miliseconds")]
    public async Task ClickElement(string elementSelector, MouseClick click, int milliseconds)
    {
        await htmlElementActionDriver.ClickElementAsync(elementSelector, click, milliseconds);
    }

    /// <summary>
    ///     When step: Hovers over the specified element for the specified duration.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="seconds">The number of seconds to keep the pointer over the element.</param>
    [When("the element '(.*)' is hovered on for '(.*)' seconds")]
    public async Task HoverElement(string elementSelector, double seconds)
    {
        await htmlElementActionDriver.HoverElementAsync(elementSelector, seconds);
    }

    /// <summary>
    ///     When step: Hovers over the specified element for one second.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [When("the element '(.*)' is hovered on")]
    public async Task HoverElement(string elementSelector)
    {
        await htmlElementActionDriver.HoverElementAsync(elementSelector, 1d);
    }

    /// <summary>
    ///     When step: Enters the specified value into the specified element.
    /// </summary>
    /// <param name="value">The value to enter.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [When("the value '(.*)' is entered into the element '(.*)'")]
    public async Task EnterValue(string value, string elementSelector)
    {
        await htmlElementActionDriver.EnterValueAsync(elementSelector, value);
    }

    /// <summary>
    ///     When step: Enters a multiline value into the specified element.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="value">The multiline value to enter.</param>
    [When("the following value is entered into the element '(.*)':")]
    public async Task EnterValueMultiline(string elementSelector, string value)
    {
        await htmlElementActionDriver.EnterValueAsync(elementSelector, value);
    }

    /// <summary>
    ///     When step: Clears the value of the specified element.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [When("the element '(.*)' is cleared")]
    public async Task ClearElement(string elementSelector)
    {
        await htmlElementActionDriver.ClearElementAsync(elementSelector);
    }

    /// <summary>
    ///     When step: Sets the specified checkable element to checked, unchecked, or indeterminate.
    /// </summary>
    /// <param name="elementName">The CSS or Playwright locator selector for the element.</param>
    /// <param name="checkBoxState">The checkbox state to apply.</param>
    [When("the element '(.*)' is (checked|unchecked|indeterminate)")]
    public async Task SetElementCheckState(string elementName, CheckBoxCheckState checkBoxState)
    {
        await htmlElementActionDriver.SetCheckedStateAsync(elementName, checkBoxState);
    }

    /// <summary>
    ///     When step: Selects the specified item in the specified select element.
    /// </summary>
    /// <param name="itemName">The item value or label to select.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [When("the item '(.*)' is selected in element '(.*)'")]
    public async Task SelectItem(string itemName, string elementSelector)
    {
        await htmlElementActionDriver.SelectItemsAsync([itemName], elementSelector);
    }

    /// <summary>
    ///     When step: Selects the specified item in the specified select element.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="items">The data table containing item values or labels in an "Item Name" column.</param>
    [When("the following items are selected in element '(.*)'")]
    public async Task SelectItems(string elementSelector, DataTable items)
    {
        var itemNames = items.Rows.Select(row => row["Item Name"].ToString()).ToList();
        await htmlElementActionDriver.SelectItemsAsync(itemNames, elementSelector);
    }

    /// <summary>
    ///     When step: Selects the specified file in the specified file input element.
    /// </summary>
    /// <param name="fileName">The file path to select.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    [When("the file '(.*)' is selected in element '(.*)'")]
    public async Task SelectFile(string fileName, string elementSelector)
    {
        await htmlElementActionDriver.SelectFilesAsync([fileName], elementSelector);
    }

    /// <summary>
    ///     When step: Selects the files listed in the data table in the specified file input element.
    /// </summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element.</param>
    /// <param name="fileNames">The data table containing file paths in a "File Name" column.</param>
    [When("the following files are selected in element '(.*)'")]
    public async Task SelectFiles(string elementSelector, DataTable fileNames)
    {
        var files = fileNames.Rows.Select(row => row["File Name"].ToString()).ToList();
        await htmlElementActionDriver.SelectFilesAsync(files, elementSelector);
    }

    /// <summary>When step: Drags an element onto another element.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element to drag.</param>
    /// <param name="targetElementSelector">The CSS or Playwright locator selector for the drop target.</param>
    [When("the element '(.*)' is dragged onto element '(.*)'")]
    public async Task DragOnto(string elementSelector, string targetElementSelector)
    {
        await htmlElementActionDriver.DragOntoAsync(elementSelector, targetElementSelector);
    }

    /// <summary>When step: Drags an element to page coordinates.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element to drag.</param>
    /// <param name="posX">The horizontal destination coordinate in pixels.</param>
    /// <param name="posY">The vertical destination coordinate in pixels.</param>
    [When("the element '(.*)' is dragged to coordinates '(.*)', '(.*)'")]
    public async Task DragTo(string elementSelector, int posX, int posY)
    {
        await htmlElementActionDriver.DragToAsync(elementSelector, posX, posY);
    }

}