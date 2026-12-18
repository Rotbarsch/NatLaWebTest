using Microsoft.Playwright;
using NatLaWebTest.Core.Contracts.Settings.DeviceEmulation;

namespace NatLaWebTest.Services.BrowserManagement;

/// <summary>
///     Provides common Playwright browser initialization and disposal behavior.
/// </summary>
public abstract class BrowserManagerBase : IBrowserManager
{
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _browserContext;
    private bool _initialized;

    protected virtual bool OwnsBrowser => true;

    protected virtual bool ReuseExistingPage => true;

    /// <summary>Gets the initialized browser context.</summary>
    /// <exception cref="InvalidOperationException">The browser context has not been initialized.</exception>
    public IBrowserContext BrowserContext => _browserContext
                                             ?? throw new InvalidOperationException("Browser context is not initialized.");

    /// <summary>Creates Playwright, the browser, and the browser context.</summary>
    /// <exception cref="NotImplementedException">The browser manager has already been initialized.</exception>
    public async Task InitializeAsync(DeviceEmulationSettings? deviceEmulationSettings = null)
    {
        if (_initialized)
        {
            throw new NotImplementedException($"There already is an initialized browser context.");
        }

        _playwright = await Playwright.CreateAsync();
        _browser = await CreateBrowserAsync(_playwright);
        _browserContext = await CreateBrowserContextAsync(_browser, deviceEmulationSettings);

        _initialized = true;
    }

    /// <inheritdoc />
    public async Task SetDeviceLocation(float latitude, float longitude)
    {
        await BrowserContext.SetGeolocationAsync(new Geolocation
        {
            Latitude = latitude,
            Longitude = longitude
        });
    }

    /// <inheritdoc />
    public async Task SetDevicePermissions(string origin, IEnumerable<string> requestedPermissions)
    {
        await BrowserContext.GrantPermissionsAsync(requestedPermissions, new BrowserContextGrantPermissionsOptions
        {
            Origin = origin
        });
    }

    /// <inheritdoc />
    public async Task RevokePermissions()
    {
        await BrowserContext.ClearPermissionsAsync();
    }

    protected abstract Task<IBrowser> CreateBrowserAsync(IPlaywright playwright);

    protected virtual async Task<IBrowserContext> CreateBrowserContextAsync(IBrowser browser, DeviceEmulationSettings? deviceEmulationSettings = null)
    {
        BrowserNewContextOptions options = new BrowserNewContextOptions();

        // Device identifier
        if (!string.IsNullOrEmpty(deviceEmulationSettings?.DeviceIdentifier))
        {
            if (!_playwright!.Devices.ContainsKey(deviceEmulationSettings.DeviceIdentifier))
            {
                throw new InvalidOperationException(
                    $"Invalid device identifier: {deviceEmulationSettings.DeviceIdentifier}");
            }

            options = _playwright!.Devices[deviceEmulationSettings!.DeviceIdentifier!];
        }

        // Viewport
        if (deviceEmulationSettings?.ViewPort is not null)
        {
            options.ViewportSize = new ViewportSize
            {
                Width = deviceEmulationSettings.ViewPort.Width,
                Height = deviceEmulationSettings.ViewPort.Height
            };
        }
        if (deviceEmulationSettings?.ViewPort is not null)
        {
            options.DeviceScaleFactor = deviceEmulationSettings.ViewPort.ScaleFactor;
        }

        // IsMobile
        if (deviceEmulationSettings?.IsMobile == true)
        {
            options.IsMobile = true;
        }

        // Geolocation
        if (deviceEmulationSettings?.Geolocation is not null)
        {
            options.Geolocation = new Geolocation
            {
                Latitude = deviceEmulationSettings.Geolocation.Latitude,
                Longitude = deviceEmulationSettings.Geolocation.Longitude,
                Accuracy = deviceEmulationSettings.Geolocation.Accuracy
            };
        }

        // Offline
        if (deviceEmulationSettings?.Offline == true)
        {
            options.Offline = true;
        }

        // JavaScriptEnabled
        if (deviceEmulationSettings?.JavaScriptEnabled == false)
        {
            options.JavaScriptEnabled = false;
        }

        // Locale
        options.Locale = deviceEmulationSettings?.Locale ?? options.Locale;

        // TimezoneId
        options.TimezoneId = deviceEmulationSettings?.TimezoneId ?? options.TimezoneId;

        // UserAgent
        options.UserAgent = deviceEmulationSettings?.UserAgent ?? options.UserAgent;

        // ColorScheme
        if (deviceEmulationSettings?.ColorScheme is not null)
        {
            options.ColorScheme =
                Enum.Parse<Microsoft.Playwright.ColorScheme>(deviceEmulationSettings.ColorScheme.ToString()!, true);
        }

        // Create browser context
        var context = await browser.NewContextAsync(options);

        // Permissions
        if (deviceEmulationSettings?.Permissions is not null)
        {
            await context.GrantPermissionsAsync(deviceEmulationSettings.Permissions.Permissions,
                new BrowserContextGrantPermissionsOptions
                {
                    Origin = deviceEmulationSettings.Permissions.Origin
                });
        }

        return context;
    }

    /// <summary>Gets an existing open page or creates the initial browser page.</summary>
    /// <returns>The initial page for the scenario.</returns>
    public async Task<IPage> GetInitialPage()
    {
        var page = ReuseExistingPage ? GetOpenPages().FirstOrDefault() : null;
        return page ?? await BrowserContext.NewPageAsync();
    }

    /// <summary>Gets all currently open pages in the browser context.</summary>
    /// <returns>The open, non-closed browser pages.</returns>
    public IPage[] GetOpenPages()
    {
        return [.. BrowserContext.Pages.Where(page => !page.IsClosed)];
    }

    /// <inheritdoc />
    public virtual async ValueTask DisposeAsync()
    {
        try
        {
            if (OwnsBrowser && _browser is not null)
            {
                await _browser.CloseAsync();
            }
        }
        finally
        {
            _playwright?.Dispose();
            GC.SuppressFinalize(this);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        try
        {
            if (OwnsBrowser && _browser is not null)
            {
                _browser.CloseAsync().GetAwaiter().GetResult();
            }
        }
        finally
        {
            _playwright?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}