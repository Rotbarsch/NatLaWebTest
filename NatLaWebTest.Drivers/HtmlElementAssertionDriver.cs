using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;
using NUnit.Framework;

namespace NatLaWebTest.Drivers;

/// <summary>
///     Provides assertions for the presence and state of HTML elements on the current page.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="HtmlElementAssertionDriver" /> class.
/// </remarks>
/// <param name="htmlElementLocatorService">Service used to resolve HTML element locators.</param>
public class HtmlElementAssertionDriver(IHtmlElementLocatorService htmlElementLocatorService) : IHtmlElementAssertionDriver
{
    /// <inheritdoc />
    public async Task AssertElementExistsAsync(string elementSelector)
    {
        var element = htmlElementLocatorService.GetElementLocator(elementSelector);
        Assert.That(await element.CountAsync(), Is.GreaterThan(0), $"Element with selector '{elementSelector}' was not found.");
    }

    /// <inheritdoc />
    public async Task AssertElementDoesNotExistAsync(string elementSelector)
    {
        var element = htmlElementLocatorService.GetElementLocator(elementSelector);
        Assert.That(await element.CountAsync(), Is.Zero, $"Element with selector '{elementSelector}' was found but should not exist.");
    }

    /// <inheritdoc />
    public async Task AssertElementIsVisibleAsync(string elementSelector)
    {
        var element = htmlElementLocatorService.GetElementLocator(elementSelector);
        Assert.That(await element.CountAsync(), Is.GreaterThan(0), $"Element with selector '{elementSelector}' was not found.");
        Assert.That(await element.IsVisibleAsync(), Is.True, $"Element with selector '{elementSelector}' is not visible.");
    }

    /// <inheritdoc />
    public async Task AssertElementIsNotVisibleAsync(string elementSelector)
    {
        var element = htmlElementLocatorService.GetElementLocator(elementSelector);
        Assert.That(await element.CountAsync(), Is.GreaterThan(0), $"Element with selector '{elementSelector}' was not found.");
        Assert.That(await element.IsVisibleAsync(), Is.False, $"Element with selector '{elementSelector}' is visible but should not be.");
    }

    /// <inheritdoc />
    public async Task AssertElementIsCheckedAsync(string elementSelector)
    {
        var element = htmlElementLocatorService.GetElementLocator(elementSelector);
        Assert.That(await element.CountAsync(), Is.GreaterThan(0), $"Element with selector '{elementSelector}' was not found.");
        Assert.That(await element.IsCheckedAsync(), Is.True, $"Element with selector '{elementSelector}' is not checked.");
    }

    /// <inheritdoc />
    public async Task AssertElementIsNotCheckedAsync(string elementSelector)
    {
        var element = htmlElementLocatorService.GetElementLocator(elementSelector);
        Assert.That(await element.CountAsync(), Is.GreaterThan(0), $"Element with selector '{elementSelector}' was not found.");
        Assert.That(await element.IsCheckedAsync(), Is.False, $"Element with selector '{elementSelector}' is checked but should not be.");
    }

    /// <inheritdoc />
    public async Task AssertElementIsEnabledAsync(string elementSelector)
    {
        var element = htmlElementLocatorService.GetElementLocator(elementSelector);
        Assert.That(await element.CountAsync(), Is.GreaterThan(0), $"Element with selector '{elementSelector}' was not found.");
        Assert.That(await element.IsEnabledAsync(), Is.True, $"Element with selector '{elementSelector}' is not enabled.");
    }

    /// <inheritdoc />
    public async Task AssertElementIsNotEnabledAsync(string elementSelector)
    {
        var element = htmlElementLocatorService.GetElementLocator(elementSelector);
        Assert.That(await element.CountAsync(), Is.GreaterThan(0), $"Element with selector '{elementSelector}' was not found.");
        Assert.That(await element.IsEnabledAsync(), Is.False, $"Element with selector '{elementSelector}' is enabled but should not be.");
    }
}