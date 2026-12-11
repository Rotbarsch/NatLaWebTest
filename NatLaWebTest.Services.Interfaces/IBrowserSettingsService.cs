using NatLaWebTest.Core.Contracts.Settings;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace NatLaWebTest.Services.Interfaces;

/// <summary>
///     Provides browser settings used to launch or connect to a browser.
/// </summary>
public interface IBrowserSettingsService : IGenericRotbarschReqnrollSettingsService
{
    /// <summary>
    ///     Gets the configured browser launch or connection mode.
    /// </summary>
    /// <returns>The browser mode.</returns>
    BrowserMode GetBrowserMode();

    /// <summary>
    ///     Gets the Chrome DevTools Protocol endpoint used to connect to an existing browser.
    /// </summary>
    /// <returns>The CDP endpoint URL, or <see langword="null" /> when not configured.</returns>
    string? GetChromeDevToolProtocolEndpointUrl();

    /// <summary>
    ///     Gets additional command-line arguments for the browser process.
    /// </summary>
    /// <returns>The browser arguments, or <see langword="null" /> when not configured.</returns>
    IEnumerable<string>? GetBrowserArguments();

    /// <summary>
    ///     Gets the path to an installed browser executable.
    /// </summary>
    /// <returns>The browser executable path, or <see langword="null" /> when not configured.</returns>
    string? GetBrowserExecutablePath();
}
