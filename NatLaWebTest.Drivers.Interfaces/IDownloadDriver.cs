namespace NatLaWebTest.Drivers.Interfaces;

/// <summary>
///     Defines operations for canceling, saving, and asserting browser downloads.
/// </summary>
public interface IDownloadDriver
{
    /// <summary>Cancels the download with the specified file name.</summary>
    /// <param name="fileName">The suggested file name of the download.</param>
    Task CancelDownloadAsync(string fileName);

    /// <summary>Saves the download with the specified file name to a target path.</summary>
    /// <param name="fileName">The suggested file name of the download.</param>
    /// <param name="targetPath">The path where the downloaded file should be saved.</param>
    Task SaveDownloadAsync(string fileName, string targetPath);

    /// <summary>Asserts that a download with the specified file name was initiated.</summary>
    /// <param name="fileName">The suggested file name of the download.</param>
    void AssertDownloadExists(string fileName);
}