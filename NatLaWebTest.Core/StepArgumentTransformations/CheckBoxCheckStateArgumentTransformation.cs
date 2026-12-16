using NatLaWebTest.Core.Contracts.HtmlElementState;
using Reqnroll;

namespace NatLaWebTest.Core.StepArgumentTransformations;

/// <summary>
///     Converts checkbox state expressions in feature steps to <see cref="CheckBoxCheckState" /> values.
/// </summary>
[Binding]
public class CheckBoxCheckStateArgumentTransformation
{
    /// <summary>
    ///     Transforms a feature-step checkbox state expression into a <see cref="CheckBoxCheckState" /> value.
    /// </summary>
    /// <param name="expression">The checkbox state: checked, unchecked, or indeterminate.</param>
    /// <returns>The parsed checkbox state.</returns>
    /// <exception cref="FormatException">The expression does not identify a valid checkbox state.</exception>
    [StepArgumentTransformation]
    public static CheckBoxCheckState TransformCheckBoxCheckState(string expression)
    {
        if (Enum.TryParse<CheckBoxCheckState>(expression, true, out var state))
        {
            return state;
        }

        throw new FormatException($"Invalid checkbox check state: '{expression}'. Valid values are: {string.Join(", ", Enum.GetNames<CheckBoxCheckState>())}.");
    }
}