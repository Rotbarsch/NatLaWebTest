namespace NatLaWebTest.Core.Contracts.Settings.TestReport;

/// <summary>Configures test-report generation.</summary>
public record TestReportSettings
{
    /// <summary>Gets or sets whether test reporting is enabled.</summary>
    public bool Enabled { get; set; } = true;
    /// <summary>Gets or sets the Handlebars output-directory template.</summary>
    public string? DirectoryTemplate { get; set; }
    /// <summary>Gets or sets the Handlebars report-file-name template.</summary>
    public string? FileNameTemplate { get; set; }
    /// <summary>Gets or sets the path to a custom report template.</summary>
    public string? ReportTemplate { get; set; } = null;
    /// <summary>Gets or sets the report output scope.</summary>
    public ReportScope ReportScope { get; set; } = ReportScope.TestRun;
    /// <summary>Gets or sets screenshot capture settings.</summary>
    public ScreenshotSettings ScreenshotSettings { get; set; } = new();
}