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

    Task EnterValueAsync(string elementSelector, string value);
    Task ClearElementAsync(string elementSelector);
    Task SetCheckedStateAsync(string elementName, CheckBoxCheckState checkBoxState);
    Task SelectItemAsync(string itemName, string elementSelector);
    Task SelectFilesAsync(List<string> list, string elementSelector);
}