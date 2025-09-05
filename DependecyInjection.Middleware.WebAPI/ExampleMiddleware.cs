
namespace DependecyInjection.Middleware.WebAPI;

public class ExampleMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {

        await next(context);
    }
       
}
