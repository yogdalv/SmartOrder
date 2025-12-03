using MassTransit;
using Notification.Domain.Entities;
using Notification.Domain.Repositories;
using Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Serilog;

namespace Notification.Application.Consumers
{
    public class OrderNotificationConsumer : IConsumer<OrderCreatedEvent>
    {
        private readonly INotificationRepository _notificationRepository;

        public OrderNotificationConsumer(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            var evt = context.Message;
           // Log.Information("Order {OrderId} created for Customer {CustomerId}. Total: {Total}", evt.OrderId, evt.CustomerId, evt.TotalAmount);
           Console.WriteLine("Order {0} created for Customer {1}. Total: {2}", evt.OrderId, evt.CustomerId, evt.TotalAmount);
            
            var message = new OrderMessage
            {
                Id = Guid.NewGuid(),
                OrderId = evt.OrderId,
                CustomerId = evt.CustomerId,    
                TotalAmount = evt.TotalAmount,
                CreatedAt = evt.CreatedAt,
                //Content = $"Your order #{evt.OrderId} of amount ₹{evt.TotalAmount} is successfully placed!",
            };

            await _notificationRepository.SaveMessageAsync(message);

            // Here call email/telegram provider


            await Task.CompletedTask;
        }
    }
}
