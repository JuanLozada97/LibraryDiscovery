using LibraryDiscovery.Application.Services;
using LibraryDiscovery.Domain;
using LibraryDiscovery.Infrastructure.OpenLibrary;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryDiscovery.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLibraryDiscoveryInfrastructure(this IServiceCollection services)
    {
        var baseAddress = new Uri("https://openlibrary.org");
        services.AddHttpClient<OpenLibraryBookSearchService>(c => c.BaseAddress = baseAddress);
        services.AddHttpClient<OpenLibraryWorkDetailsService>(c => c.BaseAddress = baseAddress);
        services.AddHttpClient<OpenLibraryAuthorWorksService>(c => c.BaseAddress = baseAddress);
        services.AddHttpClient<OpenLibraryAuthorSearchService>(c => c.BaseAddress = baseAddress);
        services.AddScoped<IBookSearchService>(sp => sp.GetRequiredService<OpenLibraryBookSearchService>());
        services.AddScoped<IWorkDetailsService>(sp => sp.GetRequiredService<OpenLibraryWorkDetailsService>());
        services.AddScoped<IAuthorWorksService>(sp => sp.GetRequiredService<OpenLibraryAuthorWorksService>());
        services.AddScoped<IAuthorSearchService>(sp => sp.GetRequiredService<OpenLibraryAuthorSearchService>());
        return services;
    }

    public static IServiceCollection AddLibraryDiscoveryApplication(this IServiceCollection services)
    {
        services.AddSingleton<ITextExtractor, BlobTextExtractor>();
        services.AddScoped<LibraryDiscoveryService>();
        return services;
    }
}
