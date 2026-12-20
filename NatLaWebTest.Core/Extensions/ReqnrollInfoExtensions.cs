using NatLaWebTest.Core.Contracts.TestReport;
using Reqnroll;
using System.Collections;

namespace NatLaWebTest.Core.Extensions;

/// <summary>Converts Reqnroll feature, scenario, and step information into test-report models.</summary>
public static class ReqnrollInfoExtensions
{
    /// <summary>Converts Reqnroll feature information to a test-report feature.</summary>
    /// <param name="info">The Reqnroll feature information.</param>
    /// <returns>The test-report feature information.</returns>
    public static FeatureInformation ToReportFeatureInformation(this FeatureInfo info)
    {
        return new FeatureInformation
        {
            Title = info.Title,
            Description = info.Description,
            Tags = info.Tags,

        };
    }

    /// <summary>Converts Reqnroll scenario information to a test-report scenario.</summary>
    /// <param name="info">The Reqnroll scenario information.</param>
    /// <returns>The test-report scenario information.</returns>
    public static ScenarioInformation ToReportScenarioInformation(this ScenarioInfo info)
    {
        return new ScenarioInformation
        {
            Title = info.Title,
            Description = info.Description,
            Tags = info.Tags,
            Arguments = info.Arguments.Cast<DictionaryEntry>().Select(arg => new ScenarioArgument(arg.Key.ToString()!, arg.Value?.ToString())).ToList()
        };
    }

    /// <summary>Converts Reqnroll step information to a test-report step.</summary>
    /// <param name="info">The Reqnroll step information.</param>
    /// <returns>The test-report step information.</returns>
    public static StepInformation ToReportStepInformation(this StepInfo info)
    {
        var t = $"{info.StepInstance.StepDefinitionType} {info.StepInstance.Text}";
        if (!string.IsNullOrEmpty(info.StepInstance.MultilineTextArgument))
        {
            t += $"{Environment.NewLine}\"\"\"{Environment.NewLine}{info.StepInstance.MultilineTextArgument}{Environment.NewLine}\"\"\"";
        }

        if (info.Table is not null)
        {
            t += $"{Environment.NewLine}{info.Table.ToString()}";
        }

        return new StepInformation
        {
            StepText = t
        };
    }

    /// <summary>Converts a Reqnroll scenario execution status to a test-report status.</summary>
    /// <param name="status">The Reqnroll execution status.</param>
    /// <returns>The corresponding test-report status.</returns>
    public static ScenarioStatus ToScenarioStatus(this ScenarioExecutionStatus status)
    {
        return Enum.Parse<ScenarioStatus>(status.ToString(), ignoreCase: true);
    }
}
