using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

/// <summary>
///     Step bindings for navigating and interacting with the current browser page.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="BrowserBindings" /> class.
/// </remarks>
/// <param name="playwrightDriver">Driver component used to control the browser.</param>
[Binding]
public class BrowserBindings(IPlaywrightDriver playwrightDriver)
{
    /// <summary>
    ///     When step: Navigates the current page to the specified URL.
    /// </summary>
    /// <param name="url">The URL to navigate to.</param>
    [When("the browser navigates to '(.*)'")]
    public async Task NavigateToUrl(string url)
    {
        await playwrightDriver.NavigateToAsync(url);
    }

    /// <summary>
    ///     When step: Stores the URL of the current page in a scenario variable.
    /// </summary>
    /// <param name="variableName">The target scenario variable name.</param>
    [When ("the URL of the current page is stored in variable '(.*)'")]
    public void StoreCurrentUrl(string variableName)
    {
        playwrightDriver.StoreCurrentUrl(variableName);        
    }
}
