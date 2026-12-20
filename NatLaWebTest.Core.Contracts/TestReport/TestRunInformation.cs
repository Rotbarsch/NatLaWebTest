namespace NatLaWebTest.Core.Contracts.TestReport;

/// <summary>Contains test-report information for an entire test run.</summary>
public record TestRunInformation
{
    /// <summary>Gets or sets the test-run start time.</summary>
    public DateTimeOffset StartTime { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>Gets or sets the completed features.</summary>
    public List<FeatureInformation> Features { get; set; } = new List<FeatureInformation>();

    /// <summary>Gets or sets the feature currently being executed.</summary>
    public FeatureInformation? CurrentFeature { get; set; }

    /// <summary>Gets or sets the test-run finish time.</summary>
    public DateTimeOffset? FinishTime { get; set; }
}