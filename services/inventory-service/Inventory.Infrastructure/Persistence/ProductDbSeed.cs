using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Persistence
{
    public static class ProductDbSeed
    {
        public static async Task SeedAsync(ProductDbContext context)
        {
            if (!context.Products.Any())
            {
                context.Products.AddRange(new[] {
                new Product { Id = Guid.NewGuid(), Name = "Laptop", Stock = 50, Price = 60000 },
                new Product { Id = Guid.NewGuid(), Name = "Mouse", Stock = 200, Price = 599 },
                new Product { Id = Guid.NewGuid(), Name = "Keyboard", Stock = 150, Price = 999 }
            });
                await context.SaveChangesAsync();
            }
        }
    }
}
