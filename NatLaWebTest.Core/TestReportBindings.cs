using NatLaWebTest.Core.Extensions;
using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;
using Reqnroll;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace NatLaWebTest.Core;

/// <summary>
///     Reqnroll lifecycle hooks that collect feature, scenario, and step information for test reports.
/// </summary>
/// <param name="testReportDriver">Driver used to record test-report lifecycle information.</param>
/// <param name="playwrightService">Service used to capture step screenshots.</param>
[Binding]
public class TestReportBindings(ITestReportDriver testReportDriver, IPlaywrightService playwrightService)
{
    /// <summary>Begins test-run report collection before any test run hooks execute.</summary>
    /// <param name="trd">The test-report driver.</param>
    [BeforeTestRun(Order = int.MinValue)]
    public static void BeforeTestRun(ITestReportDriver trd)
    {
        trd.BeginTestRun();
    }

    /// <summary>Begins report collection for a feature.</summary>
    /// <param name="feature">The Reqnroll feature context.</param>
    /// <param name="trd">The test-report driver.</param>
    [BeforeFeature(Order = int.MinValue)]
    public static void BeforeFeature(FeatureContext feature, ITestReportDriver trd)
    {
        trd.BeginFeature(feature.FeatureInfo.ToReportFeatureInformation());
    }

    /// <summary>Begins report collection for a scenario.</summary>
    /// <param name="scenario">The Reqnroll scenario context.</param>
    [BeforeScenario(Order = int.MinValue)]
    public void BeforeScenario(ScenarioContext scenario)
    {
        testReportDriver.BeginScenario(scenario.ScenarioInfo.ToReportScenarioInformation());
    }

    /// <summary>Records the completed step and captures its screenshot when screenshots are enabled.</summary>
    /// <param name="scenario">The Reqnroll scenario context.</param>
    [AfterStep(Order = int.MaxValue)]
    public async Task AfterStep(ScenarioContext scenario)
    {
        await testReportDriver.ReportStep(
            await playwrightService.TakeScreenshotAsync(),
            scenario.StepContext.StepInfo.ToReportStepInformation(),
            scenario.StepContext.Status.ToScenarioStatus(),
            scenario.StepContext.StepError);
    }

    /// <summary>Finishes report collection for a scenario.</summary>
    /// <param name="scenario">The Reqnroll scenario context.</param>
    [AfterScenario(Order = int.MaxValue)]
    public void AfterScenario(ScenarioContext scenario)
    {
        testReportDriver.FinishScenario(scenario.TestError);
    }

    /// <summary>Finishes report collection for a feature.</summary>
    /// <param name="feature">The Reqnroll feature context.</param>
    /// <param name="trd">The test-report driver.</param>
    [AfterFeature(Order = int.MaxValue)]
    public static void AfterFeature(FeatureContext feature, ITestReportDriver trd)
    {
        trd.FinishFeature(feature.TestError);
    }

    /// <summary>Finishes report collection and writes the test report.</summary>
    /// <param name="trd">The test-report driver.</param>
    /// <param name="logging">The Reqnroll test-output logging service.</param>
    [AfterTestRun(Order = int.MaxValue)]
    public static async Task AfterTestRun(ITestReportDriver trd, ITestOutputLoggingService logging)
    {
        try
        {
            await trd.FinishTestRunAsync();
        }
        catch (Exception e)
        {
            logging.WriteLine(e.Message);
        }
    }
}