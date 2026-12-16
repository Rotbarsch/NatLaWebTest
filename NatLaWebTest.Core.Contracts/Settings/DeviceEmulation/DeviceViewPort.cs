namespace NatLaWebTest.Core.Contracts.Settings.DeviceEmulation;

/// <summary>
///     Describes the viewport dimensions and scale factor for an emulated device.
/// </summary>
public record DeviceViewPort
{
    /// <summary>Gets or sets the viewport width in pixels.</summary>
    public int Width { get; set; }

    /// <summary>Gets or sets the viewport height in pixels.</summary>
    public int Height { get; set; }

    /// <summary>Gets or sets the device scale factor.</summary>
    public int ScaleFactor { get; set; }
}
