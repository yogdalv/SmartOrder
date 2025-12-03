using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Events
{
    public record OrderItemDto(Guid ProductId, int Quantity, decimal Price);

    public class OrderCreatedEvent
    {
        public Guid OrderId { get; init; }
        public Guid CustomerId { get; init; }
        public List<OrderItemDto> Items { get; init; } = new();
        public decimal TotalAmount { get; init; }
        public DateTime CreatedAt { get; init; }
    }

    public class OrderCreatedMessage
    {
        public Guid OrderId { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }

    //public class OrderItemDto
    //{
    //    public Guid ProductId { get; set; }
    //    public int Quantity { get; set; }
    //}
}
