namespace NatLaWebTest.Core.Contracts.Settings.DeviceEmulation;

/// <summary>
///     Describes the geographic location assigned to an emulated device.
/// </summary>
public record DeviceGeolocation
{
    /// <summary>Gets or sets the longitude in degrees.</summary>
    public float Longitude { get; set; }

    /// <summary>Gets or sets the latitude in degrees.</summary>
    public float Latitude { get; set; }

    /// <summary>Gets or sets the optional location accuracy in meters.</summary>
    public float? Accuracy { get; set; }
}
