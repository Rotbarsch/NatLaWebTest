using NatLaWebTest.Services.Interfaces;
using Reqnroll;
using Rotbarsch.Reqnroll.Services.Interfaces;
using System.Diagnostics;

namespace NatLaWebTest.Demo.WebView.Bindings;

[Binding]
public class ApplicationStarter(IVariableService variableService, IBrowserSettingsService browserSettingsService)
{
    private Process? process;

    [BeforeScenario]
    public void StartApplicationUnderTest()
    {
        var exePath = variableService.GetVariable("demoApplicationExePath");

        var testPagePath = Path.Join(Path.GetDirectoryName(exePath), "testpage.html");
        variableService.SetVariable("testPage", testPagePath);

        var cdp = browserSettingsService.GetSettings().CdpEndpointUrl;
        var cdpPort = cdp!.Split(":").Last();

        process = Process.Start(new ProcessStartInfo
        {
            UseShellExecute = false,
            FileName = exePath,
            Environment =
            {
                { "WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS", $"--remote-debugging-port={cdpPort}" }
            }
        });
    }

    [AfterScenario]
    public void StopApplicationUnderTest()
    {
        process?.Kill();
    }

}
