using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Stock { get; set; }
        public decimal Price { get; set; }

        public void ReduceStock(int qty)
        {
            if (qty <= 0) throw new ArgumentException("Quantity must be > 0");
            if (qty > Stock) throw new InvalidOperationException("Insufficient stock");
            Stock -= qty;
        }

        public void IncreaseStock(int qty)
        {
            if (qty <= 0) throw new ArgumentException("Quantity must be > 0");
            Stock += qty;
        }
    }
}
