using NatLaWebTest.Core.Contracts.Settings;
using NatLaWebTest.Services.Interfaces;
using Rotbarsch.Reqnroll.Services;

namespace NatLaWebTest.Services;

/// <summary>
///     Provides typed access to browser settings from the Reqnroll configuration.
/// </summary>
public class BrowserSettingsService : GenericRotbarschReqnrollSettingsService<NatLaPlayTestBrowserSettings>, IBrowserSettingsService
{
    /// <inheritdoc />
    public NatLaPlayTestBrowserSettings GetSettings()
    {
        return Settings;
    }
}
