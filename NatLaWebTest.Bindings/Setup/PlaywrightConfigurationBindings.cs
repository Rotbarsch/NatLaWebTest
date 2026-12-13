using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Setup;

/// <summary>
///     Step bindings for preparing Playwright browser instances.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="PlaywrightConfigurationBindings" /> class.
/// </remarks>
/// <param name="playwrightDriver">Driver component used to initialize the browser.</param>
[Binding]
public class PlaywrightConfigurationBindings(IPlaywrightDriver playwrightDriver)
{
    /// <summary>
    ///     Given step: Initializes the browser used by the current scenario.
    /// </summary>
    [Given("the browser is prepared")]
    public async Task SetupBrowser()
    {
        await playwrightDriver.InitializeAsync();
    }
}
