using DependecyInjection.Application;
using DependecyInjection.Domain;
using DependecyInjection.Infrrastructure;
using DependecyInjection.Infrrastructure.Service;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);


//Registration yapýsý
//Classýn nereden  nasýl bilgi alýp  instance üreteceðini söyler
//Service Collection
 
builder.Services.AddInfrastructure();
builder.Services.AddHostedService<BackgroundService>();
builder.Services.AddScoped<ProductCreateCommand>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddControllers();
builder.Services.AddTransient<Civi>();
builder.Services.AddTransient<Cekic>();
builder.Services.AddTransient<Builder>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IBuilder, BuilderNew>();
builder.Services.AddScoped<Product>();



var app = builder.Build();

//Execute Sýrasýnda Ýstenilen Classlardan Instance türeten mekanizma
//Service Provider

app.MapGet("/test", ([FromServices] Builder b1) =>
{

    var civi = app.Services.GetRequiredService<Civi>();
    var cekic = app.Services.GetRequiredService<Cekic>();
    var builder = new Builder(civi, cekic);
    builder.BuildHouse();
    return Results.Ok();

});

app.MapControllers();
app.Run();

public interface IBuilder
{
    void BuildHouse();
}
public class Cekic
{
    public Cekic()
    {

    }
    public void Use() { Console.WriteLine("Çekiç Kullanýldý "); }
}

public class Civi
{
    public Civi()
    {

    }
    public void Use() { Console.WriteLine("Çekiç Kullanýldý "); }
}
public class Builder : IBuilder
{
    Civi _civi;
    Cekic _cekic;

    public Builder(Civi civi, Cekic cekic)
    {
        _civi = civi;
        _cekic = cekic;
    }


    public void BuildHouse()
    {
        _cekic.Use();
        _civi.Use();
        Console.WriteLine("Ev Ýnþa Edildi");
    }
}
public class BuilderNew(Civi civi, Cekic cekic): IBuilder
{
    public void BuildHouse()
    {
        cekic.Use();
        civi.Use();
        Console.WriteLine("Ev Ýnþa Edildi");
    }
}