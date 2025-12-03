using MassTransit;
using Notification.Application.Events;
using Notification.Domain.Entities;
using Notification.Domain.Repositories;

namespace Notification.Application.Handlers
{
    public class OrderCreatedHandler : IConsumer<OrderCreatedEvent>
    {
        private readonly INotificationRepository _repo;
        public OrderCreatedHandler(INotificationRepository repo)
        {
            _repo = repo;
        }

        public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
        {
            var evt = context.Message;

            var message = new NotificationMessage
            {
                Id = Guid.NewGuid(),
                UserEmail = evt.UserEmail,
                Content = $"Your order #{evt.OrderId} of amount ₹{evt.Amount} is successfully placed!",
            };

            await _repo.SaveAsync(message);

            Console.WriteLine($"EMAIL SENT → {message.UserEmail} | {message.Content}");
        }
    }


}
