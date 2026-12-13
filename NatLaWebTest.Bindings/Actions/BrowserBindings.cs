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
    ///     When step: Switches to the open page with the specified title.
    /// </summary>
    /// <param name="title">The exact title of the page to select.</param>
    [When("the browser switches to page with title '(.*)'")]
    public async Task SwitchToPageByTitle(string title)
    {
        await playwrightDriver.SwitchToPageAsync(title);
    }

    /// <summary>
    ///     When step: Switches to the open page at the specified zero-based index.
    /// </summary>
    /// <param name="index">The zero-based index of the page to select.</param>
    [When("the browser switches to page at index (.*)")]
    public async Task SwitchToPageByIndex(int index)
    {
        await playwrightDriver.SwitchToPageAsync(index);
    }

    /// <summary>
    ///     When step: Stores the URL of the current page in a variable.
    /// </summary>
    /// <param name="variableName">The target variable name.</param>
    [When("the URL of the current page is stored in variable '(.*)'")]
    public void StoreCurrentUrl(string variableName)
    {
        playwrightDriver.StoreCurrentUrl(variableName);
    }

    /// <summary>
    /// When step: Stores the title of the current page in the specified variable.
    /// </summary>
    /// <param name="variableName">The name of the variable that receives the current page title.</param>
    [When("the title of the current page is stored in variable '(.*)'")]
    public async Task StoreCurrentTitle(string variableName)
    {
        await playwrightDriver.StorePageTitle(variableName);
    }
}
