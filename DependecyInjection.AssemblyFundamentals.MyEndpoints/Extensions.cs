using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DependecyInjection.AssemblyFundamentals.MyEndpoints;
public static class Extensions
{
    public static void AddMyEndpoints(this IServiceCollection services)
    {
        var types = Assembly.GetCallingAssembly().GetTypes().Where(i=>
        typeof(IEndpoint).IsAssignableFrom(i)
        && i.IsClass && !i.IsAbstract);

        foreach (var type in types)
        {
            services.AddTransient(typeof(IEndpoint), type);
        }
    }

    public static void MapEndPoints(this IEndpointRouteBuilder app)
    {
        var modules = app.ServiceProvider.GetServices<IEndpoint>();
        foreach (var module in modules)
        {
            module.MapEndpoints(app);
        }

    }
}
