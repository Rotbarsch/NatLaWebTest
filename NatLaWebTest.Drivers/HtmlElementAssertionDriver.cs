using Microsoft.Playwright;
using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;
using System.Text.RegularExpressions;

namespace NatLaWebTest.Drivers;

/// <summary>
///     Provides assertions for the presence and state of HTML elements on the current page.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="HtmlElementAssertionDriver" /> class.
/// </remarks>
/// <param name="htmlElementLocatorService">Service used to resolve HTML element locators.</param>
public partial class HtmlElementAssertionDriver(IHtmlElementLocatorService htmlElementLocatorService) : IHtmlElementAssertionDriver
{
    /// <inheritdoc />
    public async Task AssertElementExistsAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' was not found.").ToHaveCountAsync(1);
    }

    /// <inheritdoc />
    public async Task AssertElementDoesNotExistAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector, checkSingleElement: false);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' was found but should not exist.").ToHaveCountAsync(0);
    }

    /// <inheritdoc />
    public async Task AssertElementIsVisibleAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' is not visible.").ToBeVisibleAsync();
    }

    /// <inheritdoc />
    public async Task AssertElementIsNotVisibleAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' is visible but should not be.").Not.ToBeVisibleAsync();
    }

    /// <inheritdoc />
    public async Task AssertElementIsCheckedAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' is not checked.").ToBeCheckedAsync();
    }

    /// <inheritdoc />
    public async Task AssertElementIsNotCheckedAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' is checked but should not be.").Not.ToBeCheckedAsync();
    }

    /// <inheritdoc />
    public async Task AssertElementIsEnabledAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' is not enabled.").ToBeEnabledAsync();
    }

    /// <inheritdoc />
    public async Task AssertElementIsNotEnabledAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' is enabled but should not be.").Not.ToBeEnabledAsync();
    }

    /// <inheritdoc />
    public async Task AssertElementHasAttributeAsync(string elementSelector, string attribute)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' does not have attribute '{attribute}'.").ToHaveAttributeAsync(attribute, AnyAttributeRegex());
    }

    /// <inheritdoc />
    public async Task AssertElementDoesNotHaveAttributeAsync(string elementSelector, string attribute)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' has attribute '{attribute}'.").Not.ToHaveAttributeAsync(attribute, AnyAttributeRegex());
    }

    /// <inheritdoc />
    public async Task AssertElementHasClassAsync(string elementSelector, string className)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' does not have class '{className}'.").ToContainClassAsync(className);
    }

    /// <inheritdoc />
    public async Task AssertElementDoesNotHaveClassAsync(string elementSelector, string className)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' has class '{className}'.").Not.ToHaveClassAsync(className);
    }

    /// <inheritdoc />
    public async Task AssertElementHasInnerTextAsync(string elementSelector, string innerText)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' does not have inner text '{innerText}'.").ToHaveTextAsync(innerText);
    }

    /// <inheritdoc />
    public async Task AssertElementDoesNotHaveInnerTextAsync(string elementSelector, string innerText)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' does not have inner text '{innerText}'.").Not.ToHaveTextAsync(innerText);
    }

    /// <inheritdoc />
    public async Task AssertElementIsFocusedAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' is not focused.").ToBeFocusedAsync();
    }

    /// <inheritdoc />
    public async Task AssertElementIsNotFocusedAsync(string elementSelector)
    {
        var element = await htmlElementLocatorService.GetElementLocatorAsync(elementSelector);
        await Assertions.Expect(element, $"Element with selector '{elementSelector}' is focused.").Not.ToBeFocusedAsync();
    }

    [GeneratedRegex(".*")]
    private static partial Regex AnyAttributeRegex();
}