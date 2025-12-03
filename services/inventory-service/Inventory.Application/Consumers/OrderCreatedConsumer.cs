using Inventory.Domain.Entities;
using Inventory.Infrastructure;
using MassTransit;
using Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Application.Consumers
{
    public class OrderCreatedConsumer : IConsumer<OrderCreatedMessage>
    {
        private readonly InventoryDbContext _db;
        //public OrderCreatedConsumer(InventoryDbContext db) { _db = db; }

        //public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        //{
        //    var evt = context.Message;
        //    foreach (var it in evt.Items)
        //    {
        //        var product = await _db.Products.FindAsync(it.ProductId);
        //        if (product == null) continue; // Or create product with 0 stock

        //        if (product.Stock >= it.Quantity)
        //        {
        //            product.Stock -= it.Quantity;
        //        }
        //        else
        //        {
        //            // Could publish OrderRejectedEvent if insufficient stock
        //        }
        //    }

        //    await _db.SaveChangesAsync();
        //}

        private readonly IProductRepository _repo;

        public OrderCreatedConsumer(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task Consume(ConsumeContext<OrderCreatedMessage> context)
        {
            foreach (var item in context.Message.Items)
            {
                var product = await _repo.GetAsync(item.ProductId);
                if (product != null)
                {
                    product.ReduceStock(item.Quantity);
                    await _repo.UpdateAsync(product);
                }
            }
        }
    }
}
