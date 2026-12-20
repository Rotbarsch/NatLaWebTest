using NatLaWebTest.Core.Contracts.Settings.TestReport;
using NatLaWebTest.Core.Contracts.TestReport;

namespace NatLaWebTest.Services.Interfaces;

/// <summary>Defines lifecycle operations and in-memory test-report collection.</summary>
public interface ITestReportService
{
    /// <summary>Begins test-run report collection.</summary>
    void BeginTestRun();

    /// <summary>Begins report collection for a feature.</summary>
    /// <param name="featureInfo">The feature information.</param>
    void BeginFeature(FeatureInformation featureInfo);

    /// <summary>Begins report collection for a scenario.</summary>
    /// <param name="scenarioInfo">The scenario information.</param>
    void BeginScenario(ScenarioInformation scenarioInfo);

    /// <summary>Records a completed scenario step.</summary>
    Task ReportStep(string screenshot, StepInformation stepInfo, ScenarioStatus stepStatus, Exception? stepError);

    /// <summary>Finishes report collection for a scenario.</summary>
    /// <param name="scenarioTestError">The scenario error, when one occurred.</param>
    void FinishScenario(Exception? scenarioTestError);

    /// <summary>Finishes report collection for a feature.</summary>
    /// <param name="featureTestError">The feature error, when one occurred.</param>
    void FinishFeature(Exception? featureTestError);

    /// <summary>Finishes test-run report collection and forwards it for rendering.</summary>
    Task FinishTestRunAsync(string? testReportDirectoryTemplate, string? testReportFileNameTemplate,
        string? testReportReportTemplate, ReportScope testReportReportScope);
}
