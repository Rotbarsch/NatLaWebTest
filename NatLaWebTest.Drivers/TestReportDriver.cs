using NatLaWebTest.Core.Contracts.Settings;
using NatLaWebTest.Core.Contracts.TestReport;
using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;

namespace NatLaWebTest.Drivers;

/// <summary>Coordinates test-report lifecycle operations and applies test-report settings.</summary>
/// <param name="browserSettingsService">Service used to read test-report settings.</param>
/// <param name="testReportService">Service used to collect test-report data.</param>
public class TestReportDriver(IBrowserSettingsService browserSettingsService, ITestReportService testReportService) : ITestReportDriver
{
    private readonly NatLaPlayTestBrowserSettings _settings = browserSettingsService.GetSettings();

    /// <inheritdoc />
    public void BeginTestRun()
    {
        if (!_settings.TestReport.Enabled) return;
        testReportService.BeginTestRun();
    }

    /// <inheritdoc />
    public void BeginFeature(FeatureInformation featureInfo)
    {
        if (!_settings.TestReport.Enabled) return;
        testReportService.BeginFeature(featureInfo);
    }

    /// <inheritdoc />
    public void BeginScenario(ScenarioInformation scenarioInfo)
    {
        if (!_settings.TestReport.Enabled) return;
        testReportService.BeginScenario(scenarioInfo);
    }

    /// <inheritdoc />
    public async Task ReportStep(string screenshot, StepInformation stepInfo, ScenarioStatus stepStatus, Exception? stepError = null)
    {
        if (!_settings.TestReport.Enabled) return;
        await testReportService.ReportStepAsync(screenshot, stepInfo, stepStatus, stepError);
    }

    /// <inheritdoc />
    public void FinishScenario(Exception? scenarioTestError = null)
    {
        if (!_settings.TestReport.Enabled) return;
        testReportService.FinishScenario(scenarioTestError);
    }

    /// <inheritdoc />
    public void FinishFeature(Exception? featureTestError = null)
    {
        if (!_settings.TestReport.Enabled) return;
        testReportService.FinishFeature(featureTestError);
    }

    /// <inheritdoc />
    public async Task FinishTestRunAsync()
    {
        if (!_settings.TestReport.Enabled) return;
        await testReportService.FinishTestRunAsync(
            _settings.TestReport.DirectoryTemplate,
            _settings.TestReport.FileNameTemplate,
            _settings.TestReport.ReportTemplate,
            _settings.TestReport.ReportScope);
    }
}