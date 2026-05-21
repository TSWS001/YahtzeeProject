using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using YahtzeeProject.Application.Common.Interfaces;
using YahtzeeProject.Infrastructure.Persistence.Json;
using YahtzeeProject.Infrastructure.Persistence.Repositories;

namespace YahtzeeProject.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        var assembly = Assembly.GetAssembly(typeof(InfrastructureAssemblyMarker));
        ArgumentNullException.ThrowIfNull(assembly, nameof(assembly));

        //Stores
        services.AddSingleton<IFileStore, JsonFileStore>();

        //Repositories
        services.AddScoped<IPlayerRepository, PlayerRepository>();
        services.AddScoped<IMatchRepository, MatchRepository>();

        return services;
    }
}
