using NatLaWebTest.Core.Contracts.HtmlElementState;
using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;
using Rotbarsch.Reqnroll.Services.Interfaces;
using System.Globalization;

namespace NatLaWebTest.Drivers;

/// <summary>
///     Retrieves HTML element state and stores it in Reqnroll scenario variables.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="HtmlElementStateDriver" /> class.
/// </remarks>
/// <param name="elementLocatorService">Service used to locate HTML elements.</param>
/// <param name="variableService">Service used to store scenario variables.</param>
public class HtmlElementStateDriver(IHtmlElementLocatorService elementLocatorService, IVariableService variableService) : IHtmlElementStateDriver
{
    /// <inheritdoc />
    public async Task StoreInnerTextAsync(string elementSelector, string variableName)
    {
        var element = await elementLocatorService.GetElementLocatorAsync(elementSelector);
        var innerText = await element.InnerTextAsync();

        variableService.SetVariable(variableName, innerText);
    }

    /// <inheritdoc />
    public async Task StoreInnerHtmlAsync(string elementSelector, string variableName)
    {
        var element = await elementLocatorService.GetElementLocatorAsync(elementSelector);
        var innerText = await element.InnerHTMLAsync();

        variableService.SetVariable(variableName, innerText);
    }

    /// <inheritdoc />
    public async Task StoreAttributeValueAsync(string attributeName, string elementSelector, string variableName)
    {
        var element = await elementLocatorService.GetElementLocatorAsync(elementSelector);
        var attributeValue = await element.GetAttributeAsync(attributeName);

        variableService.SetVariable(variableName, attributeValue);
    }

    /// <inheritdoc />
    public async Task StoreComputedCssValueAsync(string cssRule, string elementSelector, string variableName)
    {
        var element = await elementLocatorService.GetElementLocatorAsync(elementSelector);

        // Keep in mind: this won't stop the test if the property doesn't exist or is invalid, it will just return an empty string
        var cssValue = await element.EvaluateAsync<string>("(el, prop) => getComputedStyle(el).getPropertyValue(prop)", cssRule);

        variableService.SetVariable(variableName, cssValue);
    }

    /// <inheritdoc />
    public async Task StoreInputValueAsync(string elementSelector, string variableName)
    {
        var element = await elementLocatorService.GetElementLocatorAsync(elementSelector);
        var inputValue = await element.InputValueAsync();

        variableService.SetVariable(variableName, inputValue);
    }

    /// <inheritdoc />
    public async Task StoreClassAsync(string elementSelector, string variableName)
    {
        var element = await elementLocatorService.GetElementLocatorAsync(elementSelector);
        var classValue = await element.GetAttributeAsync("class");

        variableService.SetVariable(variableName, classValue);
    }

    /// <inheritdoc />
    public async Task StoreElementBoundingBoxPropertyAsync(ElementBoundingBoxProperty boundingBoxProperty, string elementSelector,
        string variableName)
    {
        var element = await elementLocatorService.GetElementLocatorAsync(elementSelector);
        var boundingBox = await element.BoundingBoxAsync();

        var variableValue = boundingBoxProperty switch
        {
            ElementBoundingBoxProperty.PositionX => boundingBox?.X,
            ElementBoundingBoxProperty.PositionY => boundingBox?.Y,
            ElementBoundingBoxProperty.Width => boundingBox?.Width,
            ElementBoundingBoxProperty.Height => boundingBox?.Height,
            _ => throw new ArgumentOutOfRangeException(nameof(boundingBoxProperty), boundingBoxProperty, null)
        };

        var roundedValue = Math.Round(Convert.ToDouble(variableValue ?? 0), MidpointRounding.AwayFromZero);
        variableService.SetVariable(variableName, roundedValue.ToString(CultureInfo.InvariantCulture));
    }
}