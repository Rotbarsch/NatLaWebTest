using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

/// <summary>Step bindings for scrolling the current page and reading its dimensions and scroll offsets.</summary>
/// <param name="playwrightDriver">Driver component used to control the browser page.</param>
[Binding]
public class ScrollBindings(IPlaywrightDriver playwrightDriver)
{
    /// <summary>When step: Stores the current page viewport height in a scenario variable.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the page height is stored in variable '(.*)'")]
    public void StorePageHeight(string variableName)
    {
        playwrightDriver.StorePageHeight(variableName);
    }

    /// <summary>When step: Stores the current page viewport width in a scenario variable.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the page width is stored in variable '(.*)'")]
    public void StorePageWidth(string variableName)
    {
        playwrightDriver.StorePageWidth(variableName);
    }

    /// <summary>When step: Scrolls the current page to the specified coordinates.</summary>
    /// <param name="x">The horizontal scroll offset in pixels.</param>
    /// <param name="y">The vertical scroll offset in pixels.</param>
    [When("the current page is scrolled to coordinates '(.*)';'(.*)'")]
    public async Task ScrollToCoordinates(double x, double y)
    {
        await playwrightDriver.ScrollToCoordinatesAsync(x, y);
    }

    /// <summary>When step: Scrolls the page by the specified horizontal and vertical distances.</summary>
    /// <param name="x">The horizontal distance in pixels.</param>
    /// <param name="y">The vertical distance in pixels.</param>
    [When("the current page is scrolled by '(.*)' pixels horizontally and '(.*)' pixels vertically")]
    public async Task ScrollBy(int x, int y)
    {
        await playwrightDriver.ScrollByAsync(x, y);
    }

    /// <summary>When step: Scrolls the current page horizontally by the specified distance.</summary>
    /// <param name="x">The horizontal distance in pixels.</param>
    [When("the current page is scrolled by '(.*)' pixels horizontally")]
    public async Task ScrollByHorizontal(int x)
    {
        await playwrightDriver.ScrollByAsync(x, 0);
    }

    /// <summary>When step: Scrolls the current page vertically by the specified distance.</summary>
    /// <param name="y">The vertical distance in pixels.</param>
    [When("the current page is scrolled by '(.*)' pixels vertically")]
    public async Task ScrollByVertical(int y)
    {
        await playwrightDriver.ScrollByAsync(0, y);
    }

    /// <summary>When step: Stores the current horizontal scroll offset in a scenario variable.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the horizontal scroll position of the current page is stored in variable '(.*)'")]
    public async Task StoreHorizontalScrollPosition(string variableName)
    {
        await playwrightDriver.StoreHorizontalScrollPositionAsync(variableName);
    }

    /// <summary>When step: Stores the current vertical scroll offset in a scenario variable.</summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When("the vertical scroll position of the current page is stored in variable '(.*)'")]
    public async Task StoreVerticalScrollPosition(string variableName)
    {
        await playwrightDriver.StoreVerticalScrollPositionAsync(variableName);
    }
}