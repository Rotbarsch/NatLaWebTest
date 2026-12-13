using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.MouseClickAction;

namespace NatLaWebTest.Drivers.Extensions;

/// <summary>
///     Converts NatLaWebTest modifier key values to Playwright keyboard modifiers.
/// </summary>
public static class ModifierKeyArrayExtensions
{
    /// <summary>
    ///     Converts an array of modifier keys to Playwright keyboard modifiers.
    /// </summary>
    /// <param name="modifiers">The modifier keys to convert.</param>
    /// <returns>The corresponding Playwright keyboard modifiers.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The supplied modifier key is not supported.</exception>
    public static KeyboardModifier[] ToPlaywrightModifiers(this ModifierKey[] modifiers) =>
    [
        .. modifiers.Select(modifier => modifier switch
        {
            ModifierKey.Alt => KeyboardModifier.Alt,
            ModifierKey.Shift => KeyboardModifier.Shift,
            ModifierKey.Control => KeyboardModifier.Control,
            _ => throw new ArgumentOutOfRangeException(nameof(modifiers), modifier, null)
        })
    ];
}