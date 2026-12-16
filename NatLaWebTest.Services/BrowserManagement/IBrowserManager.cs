using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.Settings.DeviceEmulation;

namespace NatLaWebTest.Services.BrowserManagement;

/// <summary>
///     Defines initialization and page access for a managed Playwright browser.
/// </summary>
public interface IBrowserManager : IAsyncDisposable, IDisposable
{
    /// <summary>Initializes Playwright, the browser, and the browser context.</summary>
    /// <param name="deviceEmulationSettings">The device emulation settings.</param>
    Task InitializeAsync(DeviceEmulationSettings? deviceEmulationSettings = null);

    /// <summary>Gets the initial page for scenario execution.</summary>
    /// <returns>The existing or newly created initial page.</returns>
    Task<IPage> GetInitialPage();

    /// <summary>Gets the currently open browser pages.</summary>
    /// <returns>The open, non-closed browser pages.</returns>
    IPage[] GetOpenPages();

    /// <summary>Gets the initialized browser context.</summary>
    IBrowserContext BrowserContext { get; }

    /// <summary>Sets the geolocation of the browser context.</summary>
    /// <param name="latitude">The latitude in degrees.</param>
    /// <param name="longitude">The longitude in degrees.</param>
    Task SetDeviceLocation(float latitude, float longitude);

    /// <summary>Grants browser permissions for an origin.</summary>
    /// <param name="origin">The origin to which the permissions apply.</param>
    /// <param name="requestedPermissions">The Playwright permission names to grant.</param>
    Task SetDevicePermissions(string origin, IEnumerable<string> requestedPermissions);

    /// <summary>Revokes all browser permissions.</summary>
    Task RevokePermissions();
}