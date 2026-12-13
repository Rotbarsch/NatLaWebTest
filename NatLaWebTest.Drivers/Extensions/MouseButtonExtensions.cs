namespace NatLaWebTest.Drivers.Extensions;

/// <summary>
///     Converts NatLaWebTest mouse button values to Playwright mouse button values.
/// </summary>
public static class MouseButtonExtensions
{
    /// <summary>
    ///     Converts a NatLaWebTest mouse button to a Playwright mouse button.
    /// </summary>
    /// <param name="button">The mouse button to convert.</param>
    /// <returns>The corresponding Playwright mouse button.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The supplied mouse button is not supported.</exception>
    public static Microsoft.Playwright.MouseButton ToPlaywrightButton(
        this Core.Contracts.MouseClickAction.MouseButton button) =>
        button switch
        {
            Core.Contracts.MouseClickAction.MouseButton.Left => Microsoft.Playwright.MouseButton.Left,
            Core.Contracts.MouseClickAction.MouseButton.Middle => Microsoft.Playwright.MouseButton.Middle,
            Core.Contracts.MouseClickAction.MouseButton.Right => Microsoft.Playwright.MouseButton.Right,
            _ => throw new ArgumentOutOfRangeException(nameof(button), button, null)
        };

}