using NatLaWebTest.Core.Contracts.HtmlElementState;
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
    /// <param name="milliseconds">The number of milliseconds to hold the click.</param>
    Task ClickElementAsync(string elementSelector, MouseClick click, int? milliseconds = null);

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

    /// <summary>Moves keyboard focus to an HTML element.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    Task FocusElementAsync(string elementSelector);

    /// <summary>Drags an HTML element onto another element.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element to drag.</param>
    /// <param name="targetElementSelector">The CSS or Playwright locator selector for the drop target.</param>
    Task DragOntoAsync(string elementSelector, string targetElementSelector);

    /// <summary>Drags an HTML element to page coordinates.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector for the element to drag.</param>
    /// <param name="posX">The horizontal destination coordinate in pixels.</param>
    /// <param name="posY">The vertical destination coordinate in pixels.</param>
    Task DragToAsync(string elementSelector, int posX, int posY);
}