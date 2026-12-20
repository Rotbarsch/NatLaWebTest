namespace NatLaWebTest.Core.Contracts.TestReport;

/// <summary>Contains test-report information for a Reqnroll feature.</summary>
public record FeatureInformation
{
    /// <summary>Gets or sets the feature title.</summary>
    public required string Title { get; set; }
    /// <summary>Gets or sets the feature description.</summary>
    public string? Description { get; set; }
    /// <summary>Gets or sets the feature tags.</summary>
    public string[] Tags { get; set; } = [];

    /// <summary>Gets or sets the feature start time.</summary>
    public DateTimeOffset StartTime = DateTimeOffset.Now;

    /// <summary>Gets or sets the feature finish time.</summary>
    public DateTimeOffset? FinishTime { get; set; }


    /// <summary>Gets or sets the scenario currently being executed.</summary>
    public ScenarioInformation? CurrentScenario { get; set; }
    /// <summary>Gets or sets the feature-level test error.</summary>
    public Exception? TestError { get; set; }

    /// <summary>Gets or sets the completed scenarios.</summary>
    public List<ScenarioInformation> Scenarios { get; set; } = new List<ScenarioInformation>();
}