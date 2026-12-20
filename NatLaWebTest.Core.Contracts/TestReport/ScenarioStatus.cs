namespace NatLaWebTest.Core.Contracts.TestReport;

/// <summary>Identifies the status of a Reqnroll step or scenario.</summary>
public enum ScenarioStatus
{
    /// <summary>The step completed successfully.</summary>
    Ok,

    /// <summary>The step definition is pending.</summary>
    StepDefinitionPending,

    /// <summary>The step text has no matching binding.</summary>
    UndefinedStep,

    /// <summary>The step failed while executing a binding.</summary>
    BindingError,

    /// <summary>The test encountered an execution error.</summary>
    TestError,

    /// <summary>The step was skipped.</summary>
    Skipped
}