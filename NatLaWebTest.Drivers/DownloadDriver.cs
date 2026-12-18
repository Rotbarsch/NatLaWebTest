using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;

namespace NatLaWebTest.Drivers;

/// <summary>
///     Provides operations for browser download assertions and file handling.
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="DownloadDriver" /> class.
/// </remarks>
/// <param name="playwrightService">Service used to access initiated page downloads.</param>
public class DownloadDriver(IPlaywrightService playwrightService) : IDownloadDriver
{
    /// <inheritdoc />
    public async Task CancelDownloadAsync(string fileName)
    {
        await playwrightService.CancelDownloadAsync(fileName);
    }
    /// <inheritdoc />
    public async Task SaveDownloadAsync(string fileName, string targetPath)
    {
        await playwrightService.SaveDownloadAsync(fileName, targetPath);
    }
    /// <inheritdoc />
    public void AssertDownloadExists(string fileName)
    {
        playwrightService.AssertDownloadExists(fileName);
    }
}