using Microsoft.Playwright;

namespace NatLaWebTest.Core.Contracts.BrowserManagement;

/// <summary>
///     Wraps a Playwright download and exposes its file name and URL.
/// </summary>
/// <param name="download">The Playwright download to wrap.</param>
public class PlaywrightDownload(IDownload download)
{
    /// <summary>Gets the suggested file name.</summary>
    public string FileName => download.SuggestedFilename;

    /// <summary>Gets the source URL of the download.</summary>
    public string Url => download.Url;

    /// <summary>Cancels the download.</summary>
    public async Task CancelAsync()
    {
        await download.CancelAsync();
    }

    /// <summary>Saves the download to the specified target path.</summary>
    /// <param name="targetPath">The path where the downloaded file should be saved.</param>
    public async Task SaveTo(string targetPath)
    {
        await download.SaveAsAsync(targetPath);
    }
}