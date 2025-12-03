using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Domain.Entities;
using Inventory.Application.Commands;

namespace Inventory.Application.Handlers
{
    public class UpdateStockHandler
    {
        private readonly IProductRepository _repo;
        public UpdateStockHandler(IProductRepository repo) => _repo = repo;

        public async Task Handle(UpdateStockCommand cmd)
        {
            var p = await _repo.GetAsync(cmd.ProductId) ?? throw new Exception("Product not found");
            if (cmd.Delta < 0) p.ReduceStock(Math.Abs(cmd.Delta)); else p.IncreaseStock(cmd.Delta);
            await _repo.UpdateAsync(p);
        }
    }
}
