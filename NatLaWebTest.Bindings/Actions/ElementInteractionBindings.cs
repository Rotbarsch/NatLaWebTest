using NatLaWebTest.Core.Contracts;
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
        await htmlElementActionDriver.ClickElementAsync(elementSelector, click);
    }

    [When("the value '(.*)' is entered into the element '(.*)'")]
    public async Task EnterValue(string value, string elementSelector)
    {
        await htmlElementActionDriver.EnterValueAsync(elementSelector, value);
    }

    [When("the following value is entered into the element '(.*)':")]
    public async Task EnterValueMultiline(string elementSelector, string value)
    {
        await htmlElementActionDriver.EnterValueAsync(elementSelector, value);
    }

    [When("the element '(.*)' is cleared")]
    public async Task ClearElement(string elementSelector)
    {
        await htmlElementActionDriver.ClearElementAsync(elementSelector);
    }

    [When("the element '(.*)' is (checked|unchecked|indeterminate)")]
    public async Task SetElementCheckState(string elementName, CheckBoxCheckState checkBoxState)
    {
        await htmlElementActionDriver.SetCheckedStateAsync(elementName, checkBoxState);
    }

    [When("the item '(.*)' is selected in element '(.*)'")]
    public async Task SelectItem(string itemName, string elementSelector)
    {
        await htmlElementActionDriver.SelectItemAsync(itemName, elementSelector);
    }

    [When("the file '(.*)' is selected in element '(.*)'")]
    public async Task SelectFile(string fileName, string elementSelector)
    {
        await htmlElementActionDriver.SelectFilesAsync([fileName], elementSelector);
    }

    [When("the following files are selected in element '(.*)'")]
    public async Task SelectFiles(string elementSelector, DataTable fileNames)
    {
        var files = fileNames.Rows.Select(row => row["File Name"].ToString()).ToList();
        await htmlElementActionDriver.SelectFilesAsync(files, elementSelector);
    }

}