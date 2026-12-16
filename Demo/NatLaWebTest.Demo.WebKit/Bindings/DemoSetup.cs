using System.Net;
using System.Net.Sockets;
using NUnit.Framework;
using Reqnroll;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace NatLaWebTest.Demo.WebKit.Bindings;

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
    private HttpListener? _listener;
    private Task? _serverTask;

    /// <summary>
    ///     Before-scenario hook: Starts the demo page server and sets its URL variables.
    /// </summary>
    /// <remarks>
    ///     WebKit's Permissions API rejects geolocation permission queries after revocation with
    ///     <c>NotSupportedError</c>. A fresh document can still verify revocation through the Geolocation API.
    ///     Scenarios tagged <c>notWebKit</c> are marked inconclusive in this browser project.
    /// </remarks>
    [BeforeScenario]
    public void BeforeScenario(ScenarioInfo scenarioInfo)
    {
        if (scenarioInfo.CombinedTags.Contains("notWebKit"))
        {
            Assert.Inconclusive("WebKit does not support querying the geolocation permission after it is revoked.");
        }

        var currentDir = Directory.GetCurrentDirectory();
        var testPagePath = Path.GetFullPath(Path.Join(currentDir, "testpage.html"));
        var port = GetAvailablePort();
        var origin = $"http://127.0.0.1:{port}";

        _listener = new HttpListener();
        _listener.Prefixes.Add($"{origin}/");
        _listener.Start();
        _serverTask = ServeTestPageAsync(_listener, testPagePath);

        variableService.SetVariable("testPage", $"{origin}/testpage.html");
        variableService.SetVariable("testPageOrigin", origin);
    }

    /// <summary>
    ///     After-scenario hook: Stops the demo page server.
    /// </summary>
    [AfterScenario]
    public async Task AfterScenario()
    {
        if (_listener is null)
        {
            return;
        }

        try
        {
            _listener.Stop();
            if (_serverTask is not null)
            {
                await _serverTask;
            }
        }
        finally
        {
            _listener.Close();
            _listener = null;
        }
    }

    private static int GetAvailablePort()
    {
        using var portListener = new TcpListener(IPAddress.Loopback, 0);
        portListener.Start();
        return ((IPEndPoint)portListener.LocalEndpoint).Port;
    }

    private static async Task ServeTestPageAsync(HttpListener listener, string testPagePath)
    {
        while (listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await listener.GetContextAsync();
            }
            catch (HttpListenerException) when (!listener.IsListening)
            {
                return;
            }

            if (context.Request.Url?.AbsolutePath != "/testpage.html")
            {
                context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                context.Response.Close();
                continue;
            }

            var content = await File.ReadAllBytesAsync(testPagePath);
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.ContentLength64 = content.Length;
            await context.Response.OutputStream.WriteAsync(content);
            context.Response.Close();
        }
    }
}
