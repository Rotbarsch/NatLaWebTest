using Microsoft.Extensions.DependencyInjection;
using NatLaWebTest.Services.Interfaces;

namespace NatLaWebTest.Services;

/// <summary>
///     Provides dependency-injection registration for NatLaWebTest services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Registers browser settings, Playwright, and HTML element locator services with scoped lifetimes.
    /// </summary>
    /// <param name="serviceCollection">The service collection to add the registrations to.</param>
    /// <returns>The updated <see cref="IServiceCollection" />.</returns>
    public static IServiceCollection RegisterNatLaWebTestServices(this IServiceCollection serviceCollection)
    {
        serviceCollection
            .AddScoped<IBrowserSettingsService, BrowserSettingsService>()
            .AddScoped<IPlaywrightService, PlaywrightService>()
            .AddScoped<IHtmlElementLocatorService, HtmlElementLocatorService>()
            .AddSingleton<ITestReportService, TestReportService>()
            .AddScoped<ITestReportFileService, TestReportFileService>();

        return serviceCollection;
    }
}