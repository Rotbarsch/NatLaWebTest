namespace NatLaWebTest.Core.Contracts.TestReport;

/// <summary>Contains test-report information for a Reqnroll step.</summary>
public record StepInformation
{
    /// <summary>Gets or sets the rendered Reqnroll step text.</summary>
    public required string StepText { get; set; }

    /// <summary>Gets or sets the step status.</summary>
    public ScenarioStatus Status { get; set; }
    /// <summary>Gets or sets the step screenshot data URI.</summary>
    public string Screenshot { get; set; } = $"data:image/png;base64,";
    /// <summary>Gets or sets the step exception.</summary>
    public Exception? Exception { get; set; } = null;
}