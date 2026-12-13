using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

/// <summary>
///     Step bindings for executing JavaScript in the current browser page.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="JavaScriptBindings" /> class.
/// </remarks>
/// <param name="playwrightDriver">Driver component used to execute JavaScript.</param>
[Binding]
public class JavaScriptBindings(IPlaywrightDriver playwrightDriver)
{
    /// <summary>
    ///     When step: Executes the specified JavaScript code in the context of the current page.
    /// </summary>
    /// <param name="script">The JavaScript code to execute.</param>
    [When("the following JavaScript is executed:")]
    public async Task ExecuteJavaScript(string script)
    {
        await playwrightDriver.ExecuteJavaScriptAsync(script);
    }
}