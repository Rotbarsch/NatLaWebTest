using NatLaWebTest.Core.Contracts;
using Reqnroll;

namespace NatLaWebTest.Core.StepArgumentTransformations;

[Binding]
public class CheckBoxCheckStateArgumentTransformation
{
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