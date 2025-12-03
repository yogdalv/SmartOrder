using Notification.Domain.Entities;
using Notification.Domain.Repositories;
using Notification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Shared.Events;


namespace Notification.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly NotificationDbContext _db;
        public NotificationRepository(NotificationDbContext db) => _db = db;

        public async Task SaveAsync(NotificationMessage msg)
        {
            _db.Notifications.Add(msg);
            await _db.SaveChangesAsync();
        }

        public async Task<List<NotificationMessage>> GetAllAsync()
            => await _db.Notifications.ToListAsync();

        public async Task SaveMessageAsync(OrderMessage msg)
        {
            _db.OrderMessage.Add(msg);
            await _db.SaveChangesAsync();
        }

        public async Task<List<OrderMessage>> GetAllMessageAsync()
        {
             return await _db.OrderMessage.ToListAsync();
        }
    }
}
