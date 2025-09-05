using DependecyInjection.Application;
using DependecyInjection.Infrrastructure.Service;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DependecyInjection.Infrrastructure;
public static class ServiceRegister
{

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();


        services.Scan(action => action
        .FromAssemblies(typeof(ServiceRegister).Assembly)
        .AddClasses(publicOnly: false)
        .UsingRegistrationStrategy(RegistrationStrategy.Skip)
        .AsImplementedInterfaces()
        .WithScopedLifetime()
        );

            return services;
    }
}
