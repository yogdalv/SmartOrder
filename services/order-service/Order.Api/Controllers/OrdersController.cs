using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MassTransit;
using Order.Domain.Entities;
using Order.Infrastructure;
using Shared.Events;

namespace Order.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderDbContext _db;
        private readonly IPublishEndpoint _publisher;

        public OrdersController(OrderDbContext db, IPublishEndpoint publisher)
        {
            _db = db;
            _publisher = publisher;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderRequest req)
        {
            var order = new Order.Domain.Entities.Order
            {
                Id = Guid.NewGuid(),
                CustomerId = req.CustomerId,
                TotalAmount = req.Items.Sum(i => i.Price * i.Quantity),
                Items = req.Items.Select(i => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };

            await _db.Orders.AddAsync(order);
            await _db.SaveChangesAsync();

            var evt = new OrderCreatedEvent
            {
                OrderId = order.Id,
                CustomerId = order.CustomerId,
                Items = order.Items.Select(i => new OrderItemDto(i.ProductId, i.Quantity, i.Price)).ToList(),
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt
            };

            await _publisher.Publish(evt);

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }

    public record CreateOrderRequest(Guid CustomerId, List<CreateOrderItem> Items);
    public record CreateOrderItem(Guid ProductId, int Quantity, decimal Price);
}
