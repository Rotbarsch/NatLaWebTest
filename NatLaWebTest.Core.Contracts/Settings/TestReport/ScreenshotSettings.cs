namespace NatLaWebTest.Core.Contracts.Settings.TestReport;

/// <summary>Configures test-report screenshots.</summary>
public record ScreenshotSettings
{
    /// <summary>Gets or sets whether step screenshots are captured.</summary>
    public bool EnableScreenshots { get; set; } = true;
    /// <summary>Gets or sets the screenshot image format.</summary>
    public ScreenshotFormat ScreenshotFormat { get; set; } = ScreenshotFormat.Jpeg;
    /// <summary>Gets or sets the JPEG screenshot compression quality from 0 to 100.</summary>
    public int ScreenshotQuality { get; set; } = 80;
}