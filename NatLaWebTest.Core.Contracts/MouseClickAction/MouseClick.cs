namespace NatLaWebTest.Core.Contracts.MouseClickAction;

/// <summary>
///     Describes a mouse click action, including its button, modifiers, and click type.
/// </summary>
public record MouseClick
{
    /// <summary>Gets the mouse button used for the click.</summary>
    public MouseButton Button { get; init; } = MouseButton.Left;

    /// <summary>Gets the modifier keys held during the click.</summary>
    public ModifierKey[] Modifiers { get; init; } = [];

    /// <summary>Gets whether the click is single or double.</summary>
    public ClickType ClickType { get; init; } = ClickType.Single;
}