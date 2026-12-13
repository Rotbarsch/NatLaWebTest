using NatLaWebTest.Core.Contracts.MouseClickAction;
using Reqnroll;
using System.Text.RegularExpressions;

namespace NatLaWebTest.Core.StepArgumentTransformations;

/// <summary>
///     Converts mouse action expressions in feature steps to <see cref="MouseClick" /> values.
/// </summary>
[Binding]
public partial class MouseClickStepArgumentTransformation
{
    [GeneratedRegex(@"(?ix)^(?<modifiers>(?:(?:ALT|SHIFT|CTRL)\s*\+\s*)*)(?<button>LEFT|MIDDLE|RIGHT)?\s*(?<clickType>DOUBLE\s+CLICKED|CLICKED)$")]
    private static partial Regex ExpressionRegex();

    /// <summary>
    ///     Transforms a feature-step mouse action expression into its structured click settings.
    /// </summary>
    /// <param name="expression">The action expression, such as <c>ALT + LEFT DOUBLE CLICKED</c>.</param>
    /// <returns>The mouse click described by the expression.</returns>
    /// <exception cref="FormatException">The expression is invalid or repeats a modifier.</exception>
    [StepArgumentTransformation]
    public static MouseClick TransformToMouseClick(string expression)
    {
        var match = ExpressionRegex().Match(expression);

        if (!match.Success)
            throw new FormatException($"Invalid mouse action: '{expression}'. See the documentation for valid click syntax.");

        var modifiers = match.Groups["modifiers"].Value;

        var modifierTokens = ModifierRegex().Matches(modifiers);

        if (modifierTokens.Count != modifierTokens
                .Select(x => x.Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count())
        {
            throw new FormatException($"Duplicate modifier: '{expression}'. See the documentation for valid click syntax.");
        }

        return new MouseClick
        {
            Button = GetMouseButton(match.Groups["button"].Value),
            ClickType = GetClickType(match.Groups["clickType"].Value),
            Modifiers = GetModifiers(modifiers)
        };
    }

    /// <summary>
    ///     Converts the modifier tokens in an action expression to modifier keys.
    /// </summary>
    /// <param name="expression">The action expression's modifier portion.</param>
    /// <returns>The modifier keys found in the expression.</returns>
    private static ModifierKey[] GetModifiers(string expression)
    {
        var result = new List<ModifierKey>();

        if (expression.Contains("alt", StringComparison.OrdinalIgnoreCase))
            result.Add(ModifierKey.Alt);

        if (expression.Contains("ctrl", StringComparison.OrdinalIgnoreCase))
            result.Add(ModifierKey.Control);

        if (expression.Contains("shift", StringComparison.OrdinalIgnoreCase))
            result.Add(ModifierKey.Shift);

        return [.. result];
    }

    /// <summary>
    ///     Converts the click-type token to its corresponding click type.
    /// </summary>
    /// <param name="expression">The action expression's click-type portion.</param>
    /// <returns>The parsed click type.</returns>
    private static ClickType GetClickType(string expression)
    {
        return expression.StartsWith("double", StringComparison.OrdinalIgnoreCase)
            ? ClickType.Double
            : ClickType.Single;
    }

    /// <summary>
    ///     Converts the button token to its corresponding mouse button.
    /// </summary>
    /// <param name="expression">The action expression's button portion.</param>
    /// <returns>The parsed mouse button, defaulting to the left button when omitted.</returns>
    private static MouseButton GetMouseButton(string expression)
    {
        return expression.ToLowerInvariant() switch
        {
            "middle" => MouseButton.Middle,
            "right" => MouseButton.Right,
            _ => MouseButton.Left
        };
    }

    [GeneratedRegex(@"ALT|SHIFT|CTRL", RegexOptions.IgnoreCase, "de-DE")]
    private static partial Regex ModifierRegex();
}