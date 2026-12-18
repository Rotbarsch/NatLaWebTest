namespace NatLaWebTest.Drivers.Interfaces;

public interface IDownloadDriver
{
    Task CancelDownloadAsync(string fileName);
    Task SaveDownloadAsync(string fileName, string targetPath);
    void AssertDownloadExists(string fileName);
}