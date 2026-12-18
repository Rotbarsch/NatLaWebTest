using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Actions;

/// <summary>
/// Provides binding steps for canceling or saving browser downloads.
/// </summary>
/// <param name="downloadDriver">The driver used to control download operations.</param>
[Binding]
public class DownloadBindings(IDownloadDriver downloadDriver)
{
    /// <summary>
    ///     When step: Cancels the download of the specified file name. No-Op if download is already completed or canceled.
    /// </summary>
    /// <param name="fileName">The file name of the download to cancel.</param>
    [When("the download of file '(.*)' is canceled")]
    public async Task CancelDownload(string fileName)
    {
        await downloadDriver.CancelDownloadAsync(fileName);
    }
    /// <summary>
    ///     When step: Waits for download of provided filename to finish and saves the file to the target path.
    /// </summary>
    /// <param name="fileName">The file name of the download to save.</param>
    /// <param name="targetPath">The target path where the download should be saved.</param>
    [When("the download of file '(.*)' is saved to '(.*)'")]
    public async Task SaveDownload(string fileName, string targetPath)
    {
        await downloadDriver.SaveDownloadAsync(fileName, targetPath);
    }
}