using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MassTransit;
using Shared.Events;
//using Serilog;

namespace Notification.Application.Consumers
{
    public class OrderNotificationConsumer : IConsumer<OrderCreatedEvent>
    {
        public Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            var evt = context.Message;
           // Log.Information("Order {OrderId} created for Customer {CustomerId}. Total: {Total}", evt.OrderId, evt.CustomerId, evt.TotalAmount);
            // Here call email/telegram provider
            return Task.CompletedTask;
        }
    }
}
