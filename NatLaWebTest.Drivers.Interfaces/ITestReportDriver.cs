using NatLaWebTest.Core.Contracts.TestReport;

namespace NatLaWebTest.Drivers.Interfaces;

/// <summary>Defines test-report lifecycle operations.</summary>
public interface ITestReportDriver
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
    /// <param name="screenshot">The screenshot data URI or an empty base64 placeholder.</param>
    /// <param name="stepInfo">The step information.</param>
    /// <param name="stepStatus">The step status.</param>
    /// <param name="stepError">The step error, when one occurred.</param>
    Task ReportStep(string screenshot, StepInformation stepInfo, ScenarioStatus stepStatus, Exception? stepError = null);

    /// <summary>Finishes report collection for a scenario.</summary>
    /// <param name="scenarioTestError">The scenario error, when one occurred.</param>
    void FinishScenario(Exception? scenarioTestError = null);

    /// <summary>Finishes report collection for a feature.</summary>
    /// <param name="featureTestError">The feature error, when one occurred.</param>
    void FinishFeature(Exception? featureTestError = null);

    /// <summary>Finishes test-run report collection and writes reports.</summary>
    Task FinishTestRunAsync();
}