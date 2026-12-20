using NatLaWebTest.Core.Contracts.Settings;
using NatLaWebTest.Core.Contracts.Settings.TestReport;
using NatLaWebTest.Core.Contracts.TestReport;
using NatLaWebTest.Services;
using NatLaWebTest.Services.Interfaces;
using NSubstitute;

namespace NatLaWebTest.Services.Tests;

/// <summary>Tests test-report file rendering and output behavior.</summary>
public class TestReportFileServiceTests
{
    private string _rootDirectory = null!;
    private string _outputDirectory = null!;

    /// <summary>Creates isolated temporary report directories.</summary>
    [SetUp]
    public void SetUp()
    {
        _rootDirectory = Path.Combine(Path.GetTempPath(), $"NatLaWebTest-{Guid.NewGuid():N}");
        _outputDirectory = Path.Combine(_rootDirectory, "reports");
        Directory.CreateDirectory(_rootDirectory);
    }

    /// <summary>Deletes the isolated temporary report directories.</summary>
    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_rootDirectory))
        {
            Directory.Delete(_rootDirectory, recursive: true);
        }
    }

    /// <summary>Verifies feature-scoped report output creates one file per feature.</summary>
    [Test]
    public async Task FinishAsyncWritesOneReportPerFeature()
    {
        var service = CreateService(ReportScope.Feature, "{{Feature.Title}}", "{{Feature.Title}}.html");
        var run = new TestRunInformation
        {
            Features =
            [
                new FeatureInformation { Title = "Checkout" },
                new FeatureInformation { Title = "Search" }
            ]
        };

        await service.FinishAsync(run);

        Assert.That(File.ReadAllText(Path.Combine(_outputDirectory, "Checkout.html")), Is.EqualTo("Checkout"));
        Assert.That(File.ReadAllText(Path.Combine(_outputDirectory, "Search.html")), Is.EqualTo("Search"));
    }

    /// <summary>Verifies scenario-scoped report output creates one file per scenario.</summary>
    [Test]
    public async Task FinishAsyncWritesOneReportPerScenario()
    {
        var service = CreateService(ReportScope.Scenario, "{{Scenario.Title}}", "{{Scenario.Title}}.html");
        var run = new TestRunInformation
        {
            Features =
            [
                new FeatureInformation
                {
                    Title = "Checkout",
                    Scenarios =
                    [
                        new ScenarioInformation { Title = "Card payment" },
                        new ScenarioInformation { Title = "Cash payment" }
                    ]
                }
            ]
        };

        await service.FinishAsync(run);

        Assert.That(File.ReadAllText(Path.Combine(_outputDirectory, "Card payment.html")), Is.EqualTo("Card payment"));
        Assert.That(File.ReadAllText(Path.Combine(_outputDirectory, "Cash payment.html")), Is.EqualTo("Cash payment"));
    }

    /// <summary>Verifies test-run report generation uses the embedded template.</summary>
    [Test]
    public async Task FinishAsyncUsesTheEmbeddedTestRunTemplate()
    {
        var service = CreateService(ReportScope.TestRun, reportTemplate: null, "report.html");
        var run = new TestRunInformation
        {
            Features =
            [
                new FeatureInformation
                {
                    Title = "Checkout",
                    Scenarios = [new ScenarioInformation { Title = "Card payment" }]
                }
            ]
        };

        await service.FinishAsync(run);

        var content = File.ReadAllText(Path.Combine(_outputDirectory, "report.html"));
        Assert.That(content, Does.Contain("Feature: Checkout"));
        Assert.That(content, Does.Contain("Scenario: Card payment"));
    }

    /// <summary>Verifies generated report names do not overwrite existing files.</summary>
    [Test]
    public async Task FinishAsyncAvoidsOverwritingWhenGeneratedFileNameAlreadyExists()
    {
        var service = CreateService(ReportScope.TestRun, "{{TestRun.StartTime}}", fileNameTemplate: null);
        var startTime = new DateTimeOffset(2025, 1, 2, 3, 4, 5, TimeSpan.Zero);
        var existingPath = Path.Combine(_outputDirectory, "TestRun_20250102030405.html");
        Directory.CreateDirectory(_outputDirectory);
        await File.WriteAllTextAsync(existingPath, "existing report");

        await service.FinishAsync(new TestRunInformation { StartTime = startTime });

        Assert.That(await File.ReadAllTextAsync(existingPath), Is.EqualTo("existing report"));
        Assert.That(await File.ReadAllTextAsync(Path.Combine(_outputDirectory, "TestRun_20250102030405_1.html")), Is.EqualTo(startTime.ToString()));
    }

    /// <summary>Verifies unsupported report scopes are rejected.</summary>
    [Test]
    public void FinishAsyncThrowsForAnUnsupportedReportScope()
    {
        var service = CreateService((ReportScope)99, "ignored", "report.html");

        Assert.That(async () => await service.FinishAsync(new TestRunInformation()),
            Throws.TypeOf<NotImplementedException>());
    }

    private TestReportFileService CreateService(ReportScope scope, string? reportTemplate, string? fileNameTemplate)
    {
        var settings = new NatLaPlayTestBrowserSettings();
        settings.TestReport.ReportScope = scope;
        settings.TestReport.DirectoryTemplate = _outputDirectory;
        settings.TestReport.FileNameTemplate = fileNameTemplate;
        if (reportTemplate is not null)
        {
            var templatePath = Path.Combine(_rootDirectory, "report.handlebars");
            File.WriteAllText(templatePath, reportTemplate);
            settings.TestReport.ReportTemplate = templatePath;
        }

        var browserSettingsService = Substitute.For<IBrowserSettingsService>();
        browserSettingsService.GetSettings().Returns(settings);
        return new TestReportFileService(browserSettingsService);
    }
}
