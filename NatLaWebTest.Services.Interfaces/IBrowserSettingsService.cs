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

    /// <summary>
    ///     Gets the default timeout in milliseconds for Playwright Expect assertions.
    /// </summary>
    /// <returns>The default Expect timeout in milliseconds.</returns>
    float GetDefaultExpectTimeout();

    /// <summary>
    ///     Gets the default timeout in milliseconds for Playwright Expect assertions that poll until a condition passes.
    /// </summary>
    /// <returns>The default Expect-to-pass timeout in milliseconds.</returns>
    float GetDefaultExpectToPassTimeout();

    /// <summary>
    /// Gets the delay in milliseconds before an action is executed. Useful for making test execution more perceptible.
    /// </summary>
    /// <returns>Delay in milliseconds.</returns>
    int GetActionDebounce();
}
