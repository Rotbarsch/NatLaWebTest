using NatLaWebTest.Core.Contracts.HtmlElementState;

namespace NatLaWebTest.Drivers.Interfaces;

/// <summary>
///     Defines operations that retrieve HTML element state and store it in scenario variables.
/// </summary>
public interface IHtmlElementStateDriver
{
    /// <summary>Gets an element's inner text and stores it in a scenario variable.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    Task StoreInnerTextAsync(string elementSelector, string variableName);

    /// <summary>Gets an element's inner HTML and stores it in a scenario variable.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    Task StoreInnerHtmlAsync(string elementSelector, string variableName);

    /// <summary>Gets an element attribute value and stores it in a scenario variable.</summary>
    /// <param name="attributeName">The name of the attribute to read.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    Task StoreAttributeValueAsync(string attributeName, string elementSelector, string variableName);

    /// <summary>Gets a computed CSS property value and stores it in a scenario variable.</summary>
    /// <param name="cssRule">The CSS property name to read.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    Task StoreComputedCssValueAsync(string cssRule, string elementSelector, string variableName);

    /// <summary>Gets an input element's value and stores it in a scenario variable.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    Task StoreInputValueAsync(string elementSelector, string variableName);

    /// <summary>Gets an element's class attribute and stores it in a scenario variable.</summary>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    Task StoreClassAsync(string elementSelector, string variableName);

    /// <summary>Gets a bounding-box property and stores its rounded value in a scenario variable.</summary>
    /// <param name="boundingBoxProperty">The bounding-box property to retrieve.</param>
    /// <param name="elementSelector">The CSS or Playwright locator selector.</param>
    /// <param name="variableName">The target scenario variable name.</param>
    Task StoreElementBoundingBoxPropertyAsync(ElementBoundingBoxProperty boundingBoxProperty, string elementSelector, string variableName);
}
