using NatLaWebTest.Drivers.Interfaces;
using NatLaWebTest.Services.Interfaces;

namespace NatLaWebTest.Drivers;

public class DownloadDriver(IPlaywrightService playwrightService) : IDownloadDriver
{
    public async Task CancelDownloadAsync(string fileName)
    {
        await playwrightService.CancelDownloadAsync(fileName);
    }
    public async Task SaveDownloadAsync(string fileName, string targetPath)
    {
        await playwrightService.SaveDownloadAsync(fileName, targetPath);
    }
    public void AssertDownloadExists(string fileName)
    {
        playwrightService.AssertDownloadExists(fileName);
    }
}