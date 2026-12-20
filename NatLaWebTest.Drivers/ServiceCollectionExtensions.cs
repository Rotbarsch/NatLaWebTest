using Microsoft.Extensions.DependencyInjection;
using NatLaWebTest.Drivers.Interfaces;

namespace NatLaWebTest.Drivers;

/// <summary>
///     Provides dependency-injection registration for NatLaWebTest drivers.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Registers the Playwright, HTML element action, assertion, and state drivers with scoped lifetimes.
    /// </summary>
    /// <param name="serviceCollection">The service collection to add the registration to.</param>
    /// <returns>The updated <see cref="IServiceCollection" />.</returns>
    public static IServiceCollection RegisterNatLaWebTestDrivers(this IServiceCollection serviceCollection)
    {
        serviceCollection
            .AddScoped<IPlaywrightDriver, PlaywrightDriver>()
            .AddScoped<IHtmlElementAssertionDriver, HtmlElementAssertionDriver>()
            .AddScoped<IHtmlElementActionDriver, HtmlElementActionDriver>()
            .AddScoped<IBrowserDialogDriver, BrowserDialogDriver>()
            .AddScoped<IHtmlElementStateDriver, HtmlElementStateDriver>()
            .AddScoped<IDownloadDriver, DownloadDriver>()
            .AddSingleton<ITestReportDriver, TestReportDriver>();

        return serviceCollection;
    }
}