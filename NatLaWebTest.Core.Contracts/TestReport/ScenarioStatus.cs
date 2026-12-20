namespace NatLaWebTest.Core.Contracts.TestReport;

/// <summary>Identifies the status of a Reqnroll step or scenario.</summary>
public enum ScenarioStatus
{
    Ok,
    StepDefinitionPending,
    UndefinedStep,
    BindingError,
    TestError,
    Skipped
}