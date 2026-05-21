using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using YahtzeeProject.Application.Common.Interfaces;

namespace YahtzeeProject.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetAssembly(typeof(ApplicationAssemblyMarker));
        ArgumentNullException.ThrowIfNull(assembly, nameof(assembly));

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
        });

        return services;
    }


}
