using NatLaWebTest.Drivers.Interfaces;
using Reqnroll;

namespace NatLaWebTest.Bindings.Assertions;

/// <summary>
/// Provides step definitions for assertions about initiated file downloads.
/// </summary>
/// <param name="downloadAssertionDriver">The driver used to assert that a file download was initiated.</param>
[Binding]
public class DownloadAssertionsBindings(IDownloadDriver downloadAssertionDriver)
{
    /// <summary>
    /// Checks whether the current page has initiated a download with the specified file name.
    /// </summary>
    /// <param name="fileName">The suggested file name of the download.</param>
    [Then("download of file '(.*)' started")]
    public void AssertDownloadExists(string fileName)
    {
        downloadAssertionDriver.AssertDownloadExists(fileName);
    }
}