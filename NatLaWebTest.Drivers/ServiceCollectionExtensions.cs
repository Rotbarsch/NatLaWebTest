using Microsoft.Extensions.DependencyInjection;
using NatLaWebTest.Drivers.Interfaces;

namespace NatLaWebTest.Drivers;

/// <summary>
///     Provides dependency-injection registration for NatLaWebTest drivers.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Registers the Playwright and HTML element assertion drivers with scoped lifetimes.
    /// </summary>
    /// <param name="serviceCollection">The service collection to add the registration to.</param>
    /// <returns>The updated <see cref="IServiceCollection" />.</returns>
    public static IServiceCollection RegisterNatLaWebTestDrivers(this IServiceCollection serviceCollection)
    {
        serviceCollection
            .AddScoped<IPlaywrightDriver, PlaywrightDriver>()
            .AddScoped<IHtmlElementAssertionDriver, HtmlElementAssertionDriver>()
            .AddScoped<IHtmlElementActionDriver, HtmlElementActionDriver>();

        return serviceCollection;
    }
}