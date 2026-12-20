namespace NatLaWebTest.Core.Contracts.Settings.TestReport;

/// <summary>Identifies the scope at which test reports are written.</summary>
public enum ReportScope
{
    /// <summary>Writes one report for the complete test run.</summary>
    TestRun,

    /// <summary>Writes one report per feature.</summary>
    Feature,

    /// <summary>Writes one report per scenario.</summary>
    Scenario
}