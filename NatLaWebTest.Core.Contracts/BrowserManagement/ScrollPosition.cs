namespace NatLaWebTest.Core.Contracts.BrowserManagement;

/// <summary>Represents the current horizontal and vertical page scroll offsets.</summary>
public record ScrollPosition
{
    /// <summary>Gets or sets the horizontal scroll offset in pixels.</summary>
    public int PositionX { get; set; }

    /// <summary>Gets or sets the vertical scroll offset in pixels.</summary>
    public int PositionY { get; set; }
}
