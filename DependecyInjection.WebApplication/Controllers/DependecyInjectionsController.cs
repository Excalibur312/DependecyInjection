using DependecyInjection.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DependecyInjection.WebApplication.Controllers;
[Route("/api/[Controller]")]
[ApiController]
public class DependecyInjectionsController (IProductService productService, ProductCreateCommand productCommand): ControllerBase
{

    [HttpGet]
    public IActionResult Get()
    {
        productCommand.Handle("Domtist");
        return Ok();
    }
}
