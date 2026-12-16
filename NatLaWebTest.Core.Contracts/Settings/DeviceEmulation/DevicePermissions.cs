namespace NatLaWebTest.Core.Contracts.Settings.DeviceEmulation;

/// <summary>
///     Describes browser permissions to grant to an emulated device for an origin.
/// </summary>
public record DevicePermissions
{
    /// <summary>Gets or sets the Playwright permission names to grant.</summary>
    public IEnumerable<string> Permissions { get; set; } = Array.Empty<string>();

    /// <summary>Gets or sets the origin to which the permissions apply.</summary>
    public required string Origin { get; set; }
}
