using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Entities
{
    public interface IProductRepository
    {
        Task<Product?> GetAsync(Guid id);
        Task UpdateAsync(Product product);
        Task<List<Product>> GetAllAsync();
    }
}
