using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

/// <summary>
///     Step bindings for typing text and pressing keys through the keyboard.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="KeyboardBindings" /> class.
/// </remarks>
/// <param name="playwrightDriver">Driver component used to send keyboard input.</param>
[Binding]
public class KeyboardBindings(IPlaywrightDriver playwrightDriver)
{
    /// <summary>
    ///     When step: Types the specified text or multiline text through the keyboard.
    /// </summary>
    /// <param name="input">The text to type.</param>
    [When("the '(.*)' is typed via keyboard:")]
    [When("the following is typed via keyboard:")]
    public async Task SendTypedKeyboardInput(string input)
    {
        await playwrightDriver.SendKeyboardTypingInputAsync(input);
    }

    /// <summary>
    ///     When step: Presses the specified key or key combination through the keyboard.
    /// </summary>
    /// <param name="key">The Playwright key name or key combination, such as <c>Enter</c> or <c>Control+A</c>.</param>
    [When("the '(.*)' key is pressed on the keyboard")]
    [When("the '(.*)' keys are pressed on the keyboard")]
    public async Task SendKey(string key)
    {
        await playwrightDriver.SendKeyAsync(key);
    }
}