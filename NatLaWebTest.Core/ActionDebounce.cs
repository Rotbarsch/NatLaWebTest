using NatLaWebTest.Services.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Core;

/// <summary>
/// Adds a configured delay before each step.
/// </summary>
/// <param name="browserSettingsService">Provides the configured action debounce duration.</param>
[Binding]
public class ActionDebounce(IBrowserSettingsService browserSettingsService)
{
    /// <summary>
    /// Waits for the configured action debounce interval before the step executes.
    /// </summary>
    [BeforeStep]
    public async Task BeforeStep()
    {
        await Task.Delay(browserSettingsService.GetSettings().ActionDebounce);
    }
}
