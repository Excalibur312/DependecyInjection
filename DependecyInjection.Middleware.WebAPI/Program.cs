using DependecyInjection.Middleware.WebAPI;
using Microsoft.AspNetCore.RateLimiting;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddExceptionHandler<ExceptionHandler>().AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddCors();
builder.Services.AddOpenApi();
builder.Services.AddRateLimiter(conf =>
{
    conf.AddFixedWindowLimiter("fixed", (opt) =>
    {


        opt.Window = TimeSpan.FromSeconds(1);

    });
});
builder.Services.AddTransient<ExampleMiddleware>();
var app = builder.Build();
app.MapOpenApi();
app.MapScalarApiReference();
app.UseHttpsRedirection();
app.UseCors(x=>x.AllowAnyOrigin()
.AllowAnyHeader()
.AllowAnyMethod()
);
app.UseStaticFiles();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseExceptionHandler();

app.UseMiddleware<ExampleMiddleware>(); //best practice dýþarýdan almak için




app.Use(async (context, next) =>
{
    await next();
});
app.MapControllers();
app.Run();
