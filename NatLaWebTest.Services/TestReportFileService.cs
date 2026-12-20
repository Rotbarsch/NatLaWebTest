using HandlebarsDotNet;
using NatLaWebTest.Core.Contracts.Settings;
using NatLaWebTest.Core.Contracts.Settings.TestReport;
using NatLaWebTest.Core.Contracts.TestReport;
using NatLaWebTest.Services.Interfaces;
using System.Globalization;

namespace NatLaWebTest.Services;

/// <summary>Renders test-report data with Handlebars templates and writes report files.</summary>
/// <param name="browserSettingsService">Service used to read test-report settings.</param>
public class TestReportFileService(IBrowserSettingsService browserSettingsService) : ITestReportFileService
{
    private readonly NatLaPlayTestBrowserSettings _settings = browserSettingsService.GetSettings();
    private TestReportSettings TestReportSettings => _settings.TestReport;

    static TestReportFileService()
    {
        Handlebars.RegisterHelper("formatDate", (writer, _, arguments) =>
        {
            if (arguments.Length != 2 || arguments[1] is not string format || string.IsNullOrEmpty(format))
            {
                throw new HandlebarsException("formatDate requires a date and a non-empty format string.");
            }

            var formatted = arguments[0] switch
            {
                DateTime date => date.ToString(format, CultureInfo.InvariantCulture),
                DateTimeOffset date => date.ToString(format, CultureInfo.InvariantCulture),
                _ => throw new HandlebarsException("formatDate requires a DateTime or DateTimeOffset value."),
            };
            writer.Write(formatted);
        });
    }

    /// <inheritdoc />
    public async Task FinishAsync(TestRunInformation testRun)
    {
        var fileContentTemplate = string.IsNullOrEmpty(TestReportSettings.ReportTemplate) ?
            GetDefaultTemplate(TestReportSettings.ReportScope) :
            GetFileContentTemplate();

        switch (TestReportSettings.ReportScope)
        {
            case ReportScope.Scenario:
                await FinishPerScenarioAsync(testRun, fileContentTemplate);
                break;
            case ReportScope.Feature:
                await FinishPerFeatureAsync(testRun, fileContentTemplate);
                break;
            case ReportScope.TestRun:
                await FinishPerTestRunAsync(testRun, fileContentTemplate);
                break;
            default:
                throw new NotImplementedException($"Report scope '{TestReportSettings.ReportScope}' is not implemented.");
        }
    }

    private async Task FinishPerScenarioAsync(TestRunInformation testRun, HandlebarsTemplate<object, object> fileContentTemplate)
    {
        foreach (var feature in testRun.Features)
        {
            foreach (var scenario in feature.Scenarios)
            {
                var data = new
                {
                    Scenario = scenario,
                };

                var fileContent = fileContentTemplate.Invoke(data);
                await WriteToFile(data, fileContent);
            }
        }
    }

    private async Task FinishPerFeatureAsync(TestRunInformation testRun, HandlebarsTemplate<object, object> fileContentTemplate)
    {
        foreach (var feature in testRun.Features)
        {
            var data = new
            {
                Feature = feature,
            };

            var fileContent = fileContentTemplate.Invoke(data);
            await WriteToFile(data, fileContent);
        }
    }

    private async Task FinishPerTestRunAsync(TestRunInformation testRun, HandlebarsTemplate<object, object> fileContentTemplate)
    {
        var data = new
        {
            TestRun = testRun,
        };
        var fileContent = fileContentTemplate.Invoke(data);
        await WriteToFile(data, fileContent);
    }

    private async Task WriteToFile(object data, string fileContent)
    {
        var scope = TestReportSettings.ReportScope;
        var directoryTemplate = Handlebars.Compile(TestReportSettings.DirectoryTemplate
            ?? $"TestResults_{{{{formatDate {scope}.StartTime 'yyyyMMdd'}}}}");
        var fileNameTemplate = Handlebars.Compile(TestReportSettings.FileNameTemplate
            ?? $"{scope}_{{{{formatDate {scope}.StartTime 'yyyyMMddHHmmss'}}}}.html");
        var directory = directoryTemplate.Invoke(data);
        var fileName = fileNameTemplate.Invoke(data);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (TestReportSettings.FileNameTemplate is not null)
        {
            await File.WriteAllTextAsync(Path.Join(directory, fileName), fileContent);
            return;
        }

        for (var suffix = 0; ; suffix++)
        {
            var candidate = suffix == 0 ? fileName : $"{Path.GetFileNameWithoutExtension(fileName)}_{suffix}{Path.GetExtension(fileName)}";
            var targetPath = Path.Join(directory, candidate);
            FileStream stream;
            try
            {
                stream = new FileStream(targetPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, useAsync: true);
            }
            catch (IOException) when (File.Exists(targetPath))
            {
                continue;
            }

            await using (stream)
            await using (var writer = new StreamWriter(stream))
            {
                await writer.WriteAsync(fileContent);
            }
            break;
        }
    }

    private HandlebarsTemplate<object, object> GetDefaultTemplate(ReportScope reportScope)
    {
        var assembly = GetType().Assembly;
        var resourceName = $"NatLaWebTest.Services.Resources.Template_{reportScope}.handlebars";
        var resourceStream = assembly.GetManifestResourceStream(resourceName);

        using var sr = new StreamReader(resourceStream!);
        var template = sr.ReadToEnd();
        return Handlebars.Compile(template);
    }

    private HandlebarsTemplate<object, object> GetFileContentTemplate()
    {
        var fileContent = File.ReadAllText(TestReportSettings.ReportTemplate!);
        return Handlebars.Compile(fileContent);
    }
}