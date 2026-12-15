namespace NatLaWebTest.Core.Contracts.Settings;

/// <summary>
///     Identifies how NatLaWebTest obtains a browser instance.
/// </summary>
public enum BrowserMode
{
    /// <summary>
    ///     Connects to an existing browser through the Chrome DevTools Protocol.
    /// </summary>
    Connect,

    /// <summary>
    ///     Launches the Playwright-bundled browser.
    /// </summary>
    LaunchBundled,

    /// <summary>
    ///     Launches a browser installed at a configured executable path.
    /// </summary>
    LaunchInstalled
}
