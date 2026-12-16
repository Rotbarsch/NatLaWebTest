using Reqnroll;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace NatLaWebTest.Demo.Chromium.Bindings;

/// <summary>
///     Provides demo-specific setup for browser scenarios.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="DemoSetup" /> class.
/// </remarks>
/// <param name="variableService">Service used to store scenario variables.</param>
[Binding]
public class DemoSetup(IVariableService variableService)
{
    /// <summary>
    ///     Before-scenario hook: Creates the demo page path scenario variable.
    /// </summary>
    [BeforeScenario]
    public void BeforeScenario()
    {
        var currentDir = Directory.GetCurrentDirectory();
        var testPagePath = Path.Join(currentDir, "testpage.html");
        var testPageUri = new Uri(Path.GetFullPath(testPagePath));

        variableService.SetVariable("testPage", testPageUri.ToString());
        variableService.SetVariable("testPageOrigin", "");
    }

    /// <summary>Marks WebKit-only scenarios as inapplicable to Chromium.</summary>
    [BeforeScenario("webKitOnly")]
    public void SkipWebKitOnlyScenario()
    {
        NUnit.Framework.Assert.Inconclusive("Test is only applicable to WebKit.");
    }
}