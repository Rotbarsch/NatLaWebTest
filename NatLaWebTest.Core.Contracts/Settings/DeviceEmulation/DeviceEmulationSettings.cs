namespace NatLaWebTest.Core.Contracts.Settings.DeviceEmulation;

/// <summary>
/// Properties mapping to Playwright Device Emulation. See https://playwright.dev/dotnet/docs/emulation for more.
///
/// Note: DeviceIdentifier is applied first. All other set properties are applied afterwards, overriding the device defaults if set.
///
/// Note: Naturally, this won't work with <see cref="NatLaPlayTestBrowserSettings.BrowserMode"/> set to <see cref="BrowserMode.Connect"/>. All settings are ignored in that case.
/// </summary>
public record DeviceEmulationSettings
{
    /// <summary>
    /// Playwright Device identifier. See https://github.com/microsoft/playwright/blob/main/packages/isomorphic/deviceDescriptorsSource.json for list of supported devices.
    /// </summary>
    public string? DeviceIdentifier { get; set; }

    /// <summary>
    /// Describes the Device Viewport.
    /// </summary>
    public DeviceViewPort? ViewPort { get; set; } = null;

    /// <summary>
    /// List of permissions like "geolocation" or "notifications" to grant to the browser context.
    /// </summary>
    public DevicePermissions? Permissions { get; set; } = null;

    /// <summary>
    /// Configures the geolocation of the device. Requires "geolocation" permission to be granted in <see cref="Permissions"/>.
    /// </summary>
    public DeviceGeolocation? Geolocation { get; set; } = null;

    /// <summary>
    /// Simulates an offline device.
    /// </summary>
    public bool Offline { get; set; }

    /// <summary>
    /// Disables JavaScript on the device.
    /// </summary>
    public bool JavaScriptEnabled { get; set; } = true;


    /// <summary>Gets or sets the user-agent string to emulate.</summary>
    public string? UserAgent { get; set; }

    /// <summary>Gets or sets whether the device should be treated as mobile.</summary>
    public bool IsMobile { get; set; }

    /// <summary>Gets or sets the locale to emulate.</summary>
    public string? Locale { get; set; }

    /// <summary>Gets or sets the IANA time-zone identifier to emulate.</summary>
    public string? TimezoneId { get; set; }

    /// <summary>Gets or sets the color scheme to emulate.</summary>
    public ColorScheme? ColorScheme { get; set; }
}