using DependecyInjection.AssemblyFundamentals.MyEndpoints;
using DependecyInjection.AssemblyFundamentals.WebAPI;
using DependecyInjection.AssemblyFundamentals.WebAPI.Modules;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
AssemblyTest assemblyTest = new AssemblyTest();
assemblyTest.Method();

builder.Services.AddMyEndpoints();

var app = builder.Build();
app.MapOpenApi();
app.MapScalarApiReference();
 
app.MapEndPoints();
app.Run();
