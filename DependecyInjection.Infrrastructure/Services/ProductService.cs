using DependecyInjection.Application;
using DependecyInjection.Domain;
using DependecyInjection.Infrrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependecyInjection.Infrrastructure.Service;
public class ProductService : IProductService
{
    public void Create(string name)
    {
        ApplicationDbContext dbContext = new();

        Product product = new Product()
        {
            Name = name,
        };

        dbContext.Products.Add(product);
        dbContext.SaveChanges();
    }
}
