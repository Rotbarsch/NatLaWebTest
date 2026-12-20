using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.HtmlElementState;
using NatLaWebTest.Core.Contracts.MouseClickAction;
using NatLaWebTest.Drivers.Extensions;
using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;

namespace NatLaWebTest.Drivers;

/// <summary>
///     Provides mouse actions for HTML elements.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="HtmlElementActionDriver" /> class.
/// </remarks>
/// <param name="htmlElementLocatorService">Service used to locate HTML elements.</param>
public class HtmlElementActionDriver(IHtmlElementLocatorService htmlElementLocatorService) : IHtmlElementActionDriver
{
    /// <summary>Clicks an element using the specified mouse action.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="click">The mouse button, modifiers, and click type to use.</param>
    /// <param name="milliseconds">The number of milliseconds to hold the click.</param>
    /// <returns>A task that represents the asynchronous click operation.</returns>
    public async Task ClickElementAsync(string elementSelector, MouseClick click, int? milliseconds = null)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);

        switch (click.ClickType)
        {
            case ClickType.Single:
                await element.ClickAsync(new LocatorClickOptions
                {
                    Button = click.Button.ToPlaywrightButton(),
                    Modifiers = click.Modifiers.ToPlaywrightModifiers(),
                    Delay = milliseconds
                });
                break;

            case ClickType.Double:
                await element.DblClickAsync(new LocatorDblClickOptions
                {
                    Button = click.Button.ToPlaywrightButton(),
                    Modifiers = click.Modifiers.ToPlaywrightModifiers(),
                    Delay = milliseconds
                });
                break;
            default:
                throw new ArgumentOutOfRangeException($"Invalid ClickType: {click.ClickType}");
        }
    }

    /// <summary>Enters a value into an HTML element.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="value">The value to enter.</param>
    /// <returns>A task that represents the asynchronous fill operation.</returns>
    public async Task EnterValueAsync(string elementSelector, string value)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await element.FillAsync(value);
    }

    /// <summary>Clears the value of an HTML element.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <returns>A task that represents the asynchronous clear operation.</returns>
    public async Task ClearElementAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await element.ClearAsync();
    }

    /// <summary>Sets the checked state of an HTML checkable element.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="checkBoxState">The state to apply.</param>
    /// <returns>A task that represents the asynchronous state change.</returns>
    public async Task SetCheckedStateAsync(string elementSelector, CheckBoxCheckState checkBoxState)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);

        if (checkBoxState == CheckBoxCheckState.Indeterminate)
        {
            await element.EvaluateAsync("(el)=>el.indeterminate = true");
        }
        else
        {
            await element.SetCheckedAsync(checkBoxState == CheckBoxCheckState.Checked);
        }
    }

    /// <summary>Selects an item in an HTML select element.</summary>
    /// <param name="itemNames">The item values or labels to select.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <returns>A task that represents the asynchronous selection operation.</returns>
    public async Task SelectItemsAsync(IEnumerable<string> itemNames, string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await element.SelectOptionAsync(itemNames);
    }

    /// <summary>Selects files for an HTML file input element.</summary>
    /// <param name="list">The file paths to select.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <returns>A task that represents the asynchronous file-selection operation.</returns>
    public async Task SelectFilesAsync(List<string> list, string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await element.SetInputFilesAsync(list);
    }

    /// <summary>Hovers over an HTML element for the specified duration.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="seconds">The number of seconds to keep the pointer over the element.</param>
    /// <returns>A task that represents the asynchronous hover operation.</returns>
    public async Task HoverElementAsync(string elementSelector, double seconds)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await element.HoverAsync();
        await Task.Delay(TimeSpan.FromSeconds(seconds));
    }

    /// <inheritdoc />
    public async Task FocusElementAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await element.FocusAsync();
    }

    /// <inheritdoc />
    public async Task DragOntoAsync(string elementSelector, string targetElementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        var targetElement = await htmlElementLocatorService.GetElementLocatorAsync(targetElementSelector);

        await element.DragToAsync(targetElement);
    }

    /// <inheritdoc />
    public async Task DragToAsync(string elementSelector, int posX, int posY)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        var mouse = element.Page.Mouse;

        await element.HoverAsync();
        await mouse.DownAsync();

        await mouse.MoveAsync(posX, posY);

        await mouse.UpAsync();
    }
}