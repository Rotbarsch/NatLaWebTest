namespace NatLaWebTest.Core.Contracts.HtmlElementState;

/// <summary>
///     Identifies the state to apply to a checkbox or similar checkable element.
/// </summary>
public enum CheckBoxCheckState
{
    /// <summary>The element is checked.</summary>
    Checked,

    /// <summary>The element is unchecked.</summary>
    Unchecked,

    /// <summary>The element is in an indeterminate state.</summary>
    Indeterminate
}