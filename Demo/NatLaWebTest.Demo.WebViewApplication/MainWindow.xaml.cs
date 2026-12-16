using System.Windows;

namespace NatLaWebTest.Demo.WebViewApplication;
/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>Initializes the demo window and loads its local test page.</summary>
    public MainWindow()
    {
        InitializeComponent();

        var htmlPath = System.IO.Path.Combine(
            System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)!,
            "testpage.html"
        );
        WebView2Control.Source = new Uri("file:///" + htmlPath.Replace("\\", "/"));

        CdpPort.Content = Environment.GetEnvironmentVariable("WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS") ??
                          "Env Variable not set";
    }
}