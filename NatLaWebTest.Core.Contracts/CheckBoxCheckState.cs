namespace NatLaWebTest.Core.Contracts;

/// <summary>
///     Identifies the state to apply to a checkbox or similar checkable element.
/// </summary>
public enum CheckBoxCheckState
{
    /// <summary>The element is checked.</summary>
    Checked = 0,

    /// <summary>The element is unchecked.</summary>
    Unchecked = 1,

    /// <summary>The element is in an indeterminate state.</summary>
    Indeterminate = 2
}
