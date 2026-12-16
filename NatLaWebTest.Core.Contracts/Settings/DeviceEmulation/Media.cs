namespace NatLaWebTest.Core.Contracts.Settings.DeviceEmulation;

/// <summary>
///     Identifies the media type to emulate.
/// </summary>
public enum Media
{
    /// <summary>No explicit media type is set.</summary>
    Null = 0,

    /// <summary>Emulates a screen media type.</summary>
    Screen = 1,

    /// <summary>Emulates a print media type.</summary>
    Print = 2
}
