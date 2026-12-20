using NatLaWebTest.Core.Contracts.Settings.TestReport;
using NatLaWebTest.Core.Contracts.TestReport;
using NatLaWebTest.Services.Interfaces;

namespace NatLaWebTest.Services;

/// <summary>Collects Reqnroll lifecycle information and forwards completed reports for rendering.</summary>
/// <param name="testReportFileService">Service used to render and write reports.</param>
public class TestReportService(ITestReportFileService testReportFileService) : ITestReportService
{
    private TestRunInformation _testRun = new TestRunInformation();

    /// <inheritdoc />
    public void BeginTestRun()
    {
        _testRun.StartTime = DateTimeOffset.Now;
    }

    /// <inheritdoc />
    public void BeginFeature(FeatureInformation featureInfo)
    {
        featureInfo.StartTime = DateTimeOffset.Now;
        _testRun.CurrentFeature = featureInfo;
    }

    /// <inheritdoc />
    public void BeginScenario(ScenarioInformation scenarioInfo)
    {
        scenarioInfo.StartTime = DateTimeOffset.Now;
        _testRun.CurrentFeature!.CurrentScenario = scenarioInfo;
    }

    /// <inheritdoc />
    public async Task ReportStepAsync(string screenshot, StepInformation stepInfo, ScenarioStatus stepStatus, Exception? stepError)
    {
        _testRun.CurrentFeature!.CurrentScenario!.Steps.Add(stepInfo with { Status = stepStatus, Screenshot = screenshot, Exception = stepError });
    }

    /// <inheritdoc />
    public void FinishScenario(Exception? scenarioTestError)
    {
        _testRun.CurrentFeature!.CurrentScenario!.FinishTime = DateTimeOffset.Now;

        if (scenarioTestError is not null)
        {
            _testRun.CurrentFeature!.CurrentScenario!.TestError = scenarioTestError;
        }

        _testRun.CurrentFeature!.Scenarios.Add(_testRun.CurrentFeature.CurrentScenario!);
        _testRun.CurrentFeature.CurrentScenario = null;
    }

    /// <inheritdoc />
    public void FinishFeature(Exception? featureTestError)
    {
        _testRun.CurrentFeature!.FinishTime = DateTimeOffset.Now;

        if (featureTestError is not null)
        {
            _testRun.CurrentFeature!.TestError = featureTestError;
        }

        _testRun.Features.Add(_testRun.CurrentFeature!);
        _testRun.CurrentFeature = null;
    }

    /// <inheritdoc />
    public async Task FinishTestRunAsync(string? testReportDirectoryTemplate, string? testReportFileNameTemplate,
        string? testReportReportTemplate, ReportScope testReportReportScope)
    {
        _testRun.FinishTime = DateTimeOffset.Now;
        await testReportFileService.FinishAsync(_testRun);
    }
}
