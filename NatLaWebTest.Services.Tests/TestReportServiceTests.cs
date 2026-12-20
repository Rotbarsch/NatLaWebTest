using NatLaWebTest.Core.Contracts.Settings.TestReport;
using NatLaWebTest.Core.Contracts.TestReport;
using NatLaWebTest.Services;
using NatLaWebTest.Services.Interfaces;
using NSubstitute;

namespace NatLaWebTest.Services.Tests;

/// <summary>Tests test-report lifecycle collection and forwarding.</summary>
public class TestReportServiceTests
{
    /// <summary>Verifies lifecycle events are recorded and the completed run is forwarded.</summary>
    [Test]
    public async Task LifecycleRecordsReportAndForwardsItWhenTheRunFinishes()
    {
        var fileService = Substitute.For<ITestReportFileService>();
        TestRunInformation? forwardedRun = null;
        fileService.FinishAsync(Arg.Do<TestRunInformation>(run => forwardedRun = run))
            .Returns(Task.CompletedTask);
        var service = new TestReportService(fileService);
        var featureError = new InvalidOperationException("Feature failed");
        var scenarioError = new InvalidOperationException("Scenario failed");
        var stepError = new InvalidOperationException("Step failed");
        var feature = new FeatureInformation { Title = "Checkout" };
        var scenario = new ScenarioInformation { Title = "Payment" };
        var step = new StepInformation { StepText = "Submit payment" };

        service.BeginTestRun();
        service.BeginFeature(feature);
        service.BeginScenario(scenario);
        await service.ReportStepAsync("screenshot-data", step, ScenarioStatus.BindingError, stepError);
        service.FinishScenario(scenarioError);
        service.FinishFeature(featureError);
        await service.FinishTestRunAsync("ignored-directory", "ignored-name", "ignored-template", ReportScope.Feature);

        var report = forwardedRun ?? throw new AssertionException("The completed test run was not forwarded.");
        Assert.That(report.StartTime, Is.Not.EqualTo(default(DateTimeOffset)));
        Assert.That(report.FinishTime, Is.Not.Null);
        Assert.That(report.CurrentFeature, Is.Null);
        Assert.That(report.Features, Has.Count.EqualTo(1));
        Assert.That(report.Features[0], Is.SameAs(feature));
        Assert.That(feature.StartTime, Is.Not.EqualTo(default(DateTimeOffset)));
        Assert.That(feature.FinishTime, Is.Not.Null);
        Assert.That(feature.TestError, Is.SameAs(featureError));
        Assert.That(feature.CurrentScenario, Is.Null);
        Assert.That(feature.Scenarios, Has.Count.EqualTo(1));
        Assert.That(feature.Scenarios[0], Is.SameAs(scenario));
        Assert.That(scenario.StartTime, Is.Not.EqualTo(default(DateTimeOffset)));
        Assert.That(scenario.FinishTime, Is.Not.Null);
        Assert.That(scenario.TestError, Is.SameAs(scenarioError));
        Assert.That(scenario.Steps, Has.Count.EqualTo(1));
        Assert.That(scenario.Steps[0].StepText, Is.EqualTo("Submit payment"));
        Assert.That(scenario.Steps[0].Status, Is.EqualTo(ScenarioStatus.BindingError));
        Assert.That(scenario.Steps[0].Screenshot, Is.EqualTo("screenshot-data"));
        Assert.That(scenario.Steps[0].Exception, Is.SameAs(stepError));
        Assert.That(step.Status, Is.EqualTo(ScenarioStatus.Ok));
        Assert.That(step.Screenshot, Is.EqualTo("data:image/png;base64,"));
        Assert.That(step.Exception, Is.Null);
        await fileService.Received(1).FinishAsync(report);
    }
}
