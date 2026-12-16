namespace NatLaWebTest.Core.Contracts.Settings.DeviceEmulation;

/// <summary>
///     Identifies the color scheme to emulate.
/// </summary>
public enum ColorScheme
{
    /// <summary>No explicit color scheme is set.</summary>
    Null = 0,

    /// <summary>The device has no preferred color scheme.</summary>
    NoPreference = 1,

    /// <summary>The light color scheme is preferred.</summary>
    Light = 2,

    /// <summary>The dark color scheme is preferred.</summary>
    Dark = 3
}
