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
    public BrowserMode GetBrowserMode()
    {
        return Settings.BrowserMode;
    }

    /// <inheritdoc />
    public string? GetChromeDevToolProtocolEndpointUrl()
    {
        return Settings.CdpEndpointUrl;
    }

    /// <inheritdoc />
    public IEnumerable<string> GetBrowserArguments()
    {
        return Settings.BrowserArguments;
    }

    /// <inheritdoc />
    public string? GetBrowserExecutablePath()
    {
        return Settings.BrowserExecutablePath;
    }

    /// <inheritdoc />
    public float GetDefaultExpectTimeout()
    {
        return Settings.DefaultExpectTimeout;
    }

    /// <inheritdoc />
    public float GetDefaultExpectToPassTimeout()
    {
        return Settings.DefaultExpectToPassTimeout;
    }

    /// <inheritdoc />
    public int GetActionDebounce()
    {
        return Settings.ActionDebounce;
    }
}
