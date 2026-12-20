namespace NatLaWebTest.Core.Contracts.TestReport;

/// <summary>Represents a scenario example or argument key and value.</summary>
/// <param name="Key">The argument name.</param>
/// <param name="Value">The argument value.</param>
public record ScenarioArgument(string Key, string? Value);