using Microsoft.AspNetCore.Diagnostics;

namespace DependecyInjection.Middleware.WebAPI;

public class ExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {

        var res = new { Message = exception.Message };
        await httpContext.Response.WriteAsJsonAsync(res);

        return true;
    }
}
