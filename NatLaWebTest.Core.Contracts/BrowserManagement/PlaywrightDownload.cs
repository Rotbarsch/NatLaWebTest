using Microsoft.Playwright;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

public class PlaywrightDownload(IDownload download)
{
    public string FileName => download.SuggestedFilename;
    public string Url => download.Url;

    public async Task CancelAsync()
    {
        await download.CancelAsync();
    }

    public async Task SaveTo(string targetPath)
    {
        await download.SaveAsAsync(targetPath);
    }
}