using Microsoft.Playwright;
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
    /// <returns>A task that represents the asynchronous click operation.</returns>
    public async Task ClickElement(string elementSelector, MouseClick click)
    {
        var element = await htmlElementLocatorService.GetElementLocator(elementSelector);

        switch (click.ClickType)
        {
            case ClickType.Single:
                await element.ClickAsync(new LocatorClickOptions
                {
                    Button = click.Button.ToPlaywrightButton(),
                    Modifiers = click.Modifiers.ToPlaywrightModifiers(),
                });
                break;

            case ClickType.Double:
                await element.DblClickAsync(new LocatorDblClickOptions
                {
                    Button = click.Button.ToPlaywrightButton(),
                    Modifiers = click.Modifiers.ToPlaywrightModifiers(),
                });
                break;
            default:
                throw new ArgumentOutOfRangeException($"Invalid ClickType: {click.ClickType}");
        }
    }

    
}