using NatLaWebTest.Core.Contracts;
using NatLaWebTest.Core.Contracts.MouseClickAction;

namespace NatLaWebTest.Drivers.Interfaces;

/// <summary>
///     Defines actions that can be performed on HTML elements.
/// </summary>
public interface IHtmlElementActionDriver
{
    /// <summary>Clicks an element using the specified mouse action.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="click">The mouse button, modifiers, and click type to use.</param>
    Task ClickElementAsync(string elementSelector, MouseClick click);

    /// <summary>Enters a value into an HTML element.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="value">The value to enter.</param>
    Task EnterValueAsync(string elementSelector, string value);

    /// <summary>Clears the value of an HTML element.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task ClearElementAsync(string elementSelector);

    /// <summary>Sets the checked state of an HTML checkable element.</summary>
    /// <param name="elementName">The CSS or Playwright locator selector.</param>
    /// <param name="checkBoxState">The state to apply.</param>
    Task SetCheckedStateAsync(string elementName, CheckBoxCheckState checkBoxState);

    /// <summary>Selects an item in an HTML select element.</summary>
    /// <param name="itemNames">The item values or labels to select.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task SelectItemsAsync(IEnumerable<string> itemNames, string elementSelector);

    /// <summary>Selects files for an HTML file input element.</summary>
    /// <param name="list">The file paths to select.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task SelectFilesAsync(List<string> list, string elementSelector);

    /// <summary>Hovers over an HTML element for the specified duration.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="seconds">The number of seconds to keep the pointer over the element.</param>
    Task HoverElementAsync(string elementSelector, double seconds);
}