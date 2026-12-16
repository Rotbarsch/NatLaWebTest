using NatLaWebTest.Services.Interfaces;
using NUnit.Framework;
using Reqnroll;
using Rotbarsch.Reqnroll.Services.Interfaces;
using System.Diagnostics;

namespace NatLaWebTest.Demo.WebView.Bindings;

/// <summary>
///     Starts and stops the WebView demo application for each scenario.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="ApplicationStarter" /> class.
/// </remarks>
/// <param name="variableService">Service used to store scenario variables.</param>
/// <param name="browserSettingsService">Service used to read the CDP browser configuration.</param>
[Binding]
public class ApplicationStarter(IVariableService variableService, IBrowserSettingsService browserSettingsService)
{
    private Process? _process;

    /// <summary>Before-scenario hook that starts the demo application and configures its test-page variable.</summary>
    [BeforeScenario]
    public void StartApplicationUnderTest(ScenarioInfo scenarioInfo)
    {
        if (scenarioInfo.CombinedTags.Contains("notWebView"))
        {
            Assert.Inconclusive($"Test is not applicable to WebView.");
        }

        var exePath = variableService.GetVariable("demoApplicationExePath");

        var testPagePath = Path.Join(Path.GetDirectoryName(exePath), "testpage.html");
        variableService.SetVariable("testPage", testPagePath);

        var cdp = browserSettingsService.GetSettings().CdpEndpointUrl;
        var cdpPort = cdp!.Split(":").Last();

        _process = Process.Start(new ProcessStartInfo
        {
            UseShellExecute = false,
            FileName = exePath,
            Environment =
            {
                { "WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS", $"--remote-debugging-port={cdpPort}" }
            }
        });
    }

    /// <summary>After-scenario hook that stops the demo application process.</summary>
    [AfterScenario]
    public void StopApplicationUnderTest()
    {
        _process?.Kill();
    }

}
