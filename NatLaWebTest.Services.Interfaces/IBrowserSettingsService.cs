using NatLaWebTest.Core.Contracts.Settings;
using Rotbarsch.Reqnroll.Services.Interfaces;

namespace NatLaWebTest.Services.Interfaces;

/// <summary>
///     Provides browser settings used to launch or connect to a browser.
/// </summary>
public interface IBrowserSettingsService : IGenericRotbarschReqnrollSettingsService
{
    /// <summary>
    /// Returns the deserialized <see cref="NatLaPlayTestBrowserSettings"/> instance.
    /// </summary>
    /// <returns>Deserialized <see cref="NatLaPlayTestBrowserSettings"/> instance.</returns>
    NatLaPlayTestBrowserSettings GetSettings();
}
