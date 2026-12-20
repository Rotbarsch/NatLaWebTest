using NatLaWebTest.Core.Contracts.Settings.DeviceEmulation;
using NatLaWebTest.Core.Contracts.Settings.TestReport;
using Rotbarsch.Reqnroll.Core.Contracts.Settings;

namespace NatLaWebTest.Core.Contracts.Settings;

/// <summary>
///     Defines browser settings used by NatLaWebTest scenarios.
/// </summary>
public record NatLaPlayTestBrowserSettings : RotbarschReqnrollSettings
{
    /// <summary>
    /// Configures properties of emulated device.
    /// </summary>
    public DeviceEmulationSettings? DeviceEmulation { get; set; } = null;

    /// <summary>
    /// Configures behaviour of reporting feature.
    /// </summary>
    public TestReportSettings TestReport { get; set; } = new TestReportSettings();

    /// <summary>
    ///     Gets or sets the browser engine to use.
    /// </summary>
    public BrowserType BrowserType { get; set; }

    /// <summary>
    ///     Gets or sets whether the browser is connected to or launched in the selected mode.
    /// </summary>
    public BrowserMode BrowserMode { get; set; }

    /// <summary>
    ///     Gets or sets the installed browser executable path.
    ///     This is only used with <see cref="BrowserMode.LaunchInstalled" />.
    /// </summary>
    public string? BrowserExecutablePath { get; set; }

    /// <summary>
    ///     Gets or sets the Chrome DevTools Protocol endpoint URL.
    ///     This is only used with <see cref="BrowserMode.Connect" />.
    /// </summary>
    public string? CdpEndpointUrl { get; set; }

    /// <summary>
    ///     Gets or sets additional command-line arguments passed to the browser process.
    /// </summary>
    public string[] BrowserArguments { get; set; } = [];

    /// <summary>
    ///     Gets or sets the default timeout in milliseconds for Playwright Expect assertions.
    /// </summary>
    public float DefaultExpectTimeout { get; set; } = 5000;

    /// <summary>
    ///     Gets or sets the default timeout in milliseconds for Playwright Expect assertions that poll until a condition passes.
    /// </summary>
    public float DefaultExpectToPassTimeout { get; set; } = 30_000;

    /// <summary>
    /// Gets or sets the delay before action execution. Useful for making test execution perceptible. Defaults to 0.
    /// </summary>
    public int ActionDebounce { get; set; } = 0;
}
