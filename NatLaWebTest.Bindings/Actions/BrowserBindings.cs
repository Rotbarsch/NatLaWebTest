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

    /// <summary>When step: Reloads the current page.</summary>
    [When("the browser reloads the current page")]
    public async Task ReloadCurrentPage()
    {
        await playwrightDriver.ReloadCurrentPageAsync();
    }

    /// <summary>When step: Closes the current page and switches to another open page.</summary>
    [When("the browser closes the current page")]
    public async Task CloseCurrentPage()
    {
        await playwrightDriver.CloseCurrentPageAsync();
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
        await playwrightDriver.StorePageTitleAsync(variableName);
    }

    /// <summary>When step: Sets the current page viewport to the specified dimensions.</summary>
    /// <param name="width">The viewport width in pixels.</param>
    /// <param name="height">The viewport height in pixels.</param>
    [When("the viewport of the current page is set to a width of '(.*)' pixels and height of '(.*)' pixels")]
    public async Task SetViewPort(int width, int height)
    {
        await playwrightDriver.SetViewPortAsync(width, height);
    }

    /// <summary>When step: Sets the emulated device geolocation.</summary>
    /// <param name="latitude">The latitude in degrees.</param>
    /// <param name="longitude">The longitude in degrees.</param>
    [When("the location of the device is set to latitude '(.*)' and longitude '(.*)'")]
    public async Task SetLocation(float latitude, float longitude)
    {
        await playwrightDriver.SetLocationAsync(latitude, longitude);
    }

    /// <summary>When step: Grants the listed browser permissions to the specified origin.</summary>
    /// <param name="origin">The origin to which the permissions apply.</param>
    /// <param name="permissions">The data table containing permission names in a "Permission Name" column.</param>
    [When("the following permissions are granted for origin '(.*)':")]
    public async Task SetPermissions(string origin, DataTable permissions)
    {
        var requestedPermissions = permissions.Rows.Select(row => row["Permission Name"].ToString()).ToList();
        await playwrightDriver.SetPermissionsAsync(origin, requestedPermissions);
    }

    /// <summary>When step: Revokes all browser permissions.</summary>
    /// <remarks>
    ///     In WebKit, a geolocation permission query may reject with <c>NotSupportedError</c> after revocation,
    ///     and an existing document may retain geolocation access. To verify revocation, request geolocation
    ///     from a fresh document on a localhost origin and check for permission denial.
    /// </remarks>
    [When("all permissions are revoked")]
    public async Task RevokePermissions()
    {
        await playwrightDriver.RevokePermissionsAsync();
    }

    /// <summary>
    /// Identifies the iframe by the provided locator and sets it as the active frame of the current page.
    /// All following element locator operations will happen on this iframe.
    /// </summary>
    /// <param name="frameLocator"></param>
    [When("the context switches to iframe '(.*)'")]
    public void SwitchToFrame(string frameLocator)
    {
        playwrightDriver.SwitchToFrame(frameLocator);
    }

    /// <summary>
    /// Ensures the currently focused iframe (if any) is un-focused and all following element locator
    /// operations happen on the main frame of the current page.
    /// </summary>
    [When("the context switches to the main frame")]
    public void SwitchToMainFrame()
    {
        playwrightDriver.SwitchToMainFrame();
    }

    /// <summary>When step: Navigates the browser to the next entry in its history.</summary>
    [When("the next history entry is navigated to")]
    public async Task NavigateToNextHistoryEntry()
    {
        await playwrightDriver.NavigateToNextHistoryEntryAsync();
    }

    /// <summary>When step: Navigates the browser to the previous entry in its history.</summary>
    [When("the previous history entry is navigated to")]
    public async Task NavigateToPreviousHistoryEntry()
    {
        await playwrightDriver.NavigateToPreviousHistoryEntryAsync();
    }
}
