using NatLaWebTest.Core.Contracts.TestReport;

namespace NatLaWebTest.Services.Interfaces;

/// <summary>Defines test-report rendering and file-writing operations.</summary>
public interface ITestReportFileService
{
    /// <summary>Renders and writes the completed test-run information.</summary>
    /// <param name="testRun">The completed test-run information.</param>
    Task FinishAsync(TestRunInformation testRun);
}
