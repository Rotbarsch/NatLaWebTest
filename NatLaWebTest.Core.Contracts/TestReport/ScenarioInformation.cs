namespace NatLaWebTest.Core.Contracts.TestReport;

/// <summary>Contains test-report information for a Reqnroll scenario.</summary>
public record ScenarioInformation
{
    /// <summary>Gets or sets the scenario title.</summary>
    public required string Title { get; set; }

    /// <summary>Gets or sets the scenario description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the scenario tags.</summary>
    public string[] Tags { get; set; } = [];

    /// <summary>Gets or sets the scenario steps.</summary>
    public List<StepInformation> Steps { get; set; }
= new List<StepInformation>();
    /// <summary>Gets or sets the scenario test error.</summary>
    public Exception? TestError { get; set; }
    /// <summary>Gets or sets the scenario arguments.</summary>
    public List<ScenarioArgument> Arguments { get; set; } = new List<ScenarioArgument>();

    /// <summary>Gets or sets the scenario finish time.</summary>
    public DateTimeOffset? FinishTime { get; set; }

    /// <summary>Gets or sets the scenario start time.</summary>
    public DateTimeOffset StartTime { get; set; }
}