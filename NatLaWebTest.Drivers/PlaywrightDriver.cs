using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace NatLaWebTest.Drivers;

/// <summary>
///     Provides high-level Playwright operations and stores page values in scenario variables.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="PlaywrightDriver" /> class.
/// </remarks>
/// <param name="playwrightService">Service used to control Playwright.</param>
/// <param name="variableService">Service used to store values in scenario variables.</param>
public class PlaywrightDriver(IPlaywrightService playwrightService, IVariableService variableService) : IPlaywrightDriver
{
    /// <inheritdoc />
    public async Task InitializeAsync()
    {
        await playwrightService.InitializeAsync();
    }

    /// <inheritdoc />
    public async Task NavigateToAsync(string url)
    {
        await playwrightService.NavigateToAsync(url);
    }

    /// <inheritdoc />
    public async Task ReloadCurrentPageAsync()
    {
        await playwrightService.ReloadCurrentPageAsync();
    }

    /// <inheritdoc />
    public async Task CloseCurrentPageAsync()
    {
        await playwrightService.CloseCurrentPageAsync();
    }

    /// <inheritdoc />
    public void SwitchToFrame(string frameLocator)
    {
        playwrightService.SwitchToFrame(frameLocator);
    }

    /// <inheritdoc />
    public void SwitchToMainFrame()
    {
        playwrightService.SwitchToMainFrame();
    }

    /// <inheritdoc />
    public async Task NavigateToNextHistoryEntryAsync()
    {
        await playwrightService.NavigateToNextHistoryEntryAsync();
    }

    /// <inheritdoc />
    public async Task NavigateToPreviousHistoryEntryAsync()
    {
        await playwrightService.NavigateToPreviousHistoryEntryAsync();
    }

    /// <inheritdoc />
    public async Task SwitchToPageAsync(string title)
    {
        await playwrightService.SwitchToPageAsync(title);
    }

    /// <inheritdoc />
    public async Task SwitchToPageAsync(int index)
    {
        await playwrightService.SwitchToPageAsync(index);
    }

    /// <inheritdoc />
    public void StoreCurrentUrl(string variableName)
    {
        var currentUrl = playwrightService.GetCurrentUrl();
        variableService.SetVariable(variableName, currentUrl);
    }

    /// <inheritdoc />
    public async Task StorePageTitleAsync(string variableName)
    {
        var pageTitle = await playwrightService.GetPageTitleAsync();
        variableService.SetVariable(variableName, pageTitle);
    }

    /// <inheritdoc />
    public async Task SendKeyboardTypingInputAsync(string input)
    {
        await playwrightService.SendKeyboardTypingInputAsync(input);
    }

    /// <inheritdoc />
    public async Task SendKeyAsync(string key)
    {
        await playwrightService.SendKeyAsync(key);
    }

    /// <inheritdoc />
    public async Task ExecuteJavaScriptAsync(string script)
    {
        await playwrightService.ExecuteJavaScriptAsync(script);
    }

    /// <inheritdoc />
    public async Task SetViewPortAsync(int width, int height)
    {
        await playwrightService.SetCurrentPageViewPortAsync(width, height);
    }

    /// <inheritdoc />
    public async Task SetLocationAsync(float latitude, float longitude)
    {
        await playwrightService.SetDeviceLocationAsync(latitude, longitude);
    }

    /// <inheritdoc />
    public async Task SetPermissionsAsync(string origin, IEnumerable<string> requestedPermissions)
    {
        await playwrightService.SetDevicePermissionsAsync(origin, requestedPermissions);
    }

    /// <inheritdoc />
    public async Task RevokePermissionsAsync()
    {
        await playwrightService.RevokePermissionsAsync();
    }

    /// <inheritdoc />
    public void StorePageHeight(string variableName)
    {
        var h = playwrightService.CurrentPage.GetHeight();
        variableService.SetVariable(variableName, h.ToString());
    }

    /// <inheritdoc />
    public void StorePageWidth(string variableName)
    {
        var w = playwrightService.CurrentPage.GetWidth();
        variableService.SetVariable(variableName, w.ToString());
    }

    /// <inheritdoc />
    public async Task ScrollToCoordinatesAsync(double scrollX, double scrollY)
    {
        await playwrightService.CurrentPage.ScrollToAsync(scrollX, scrollY);
    }

    /// <inheritdoc />
    public async Task ScrollByAsync(int scrollX, int scrollY)
    {
        await playwrightService.CurrentPage.ScrollByAsync(scrollX, scrollY);
    }

    /// <inheritdoc />
    public async Task StoreHorizontalScrollPositionAsync(string variableName)
    {
        var pos = await playwrightService.CurrentPage.GetScrollPositionAsync();
        variableService.SetVariable(variableName, pos.PositionX.ToString());
    }

    /// <inheritdoc />
    public async Task StoreVerticalScrollPositionAsync(string variableName)
    {
        var pos = await playwrightService.CurrentPage.GetScrollPositionAsync();
        variableService.SetVariable(variableName, pos.PositionY.ToString());
    }
}