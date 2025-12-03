using Microsoft.EntityFrameworkCore;
using Notification.Domain.Entities;
using Shared.Events;
namespace Notification.Infrastructure.Persistence
{
    public class NotificationDbContext : DbContext
    {
        public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options) { }

        public DbSet<NotificationMessage> Notifications => Set<NotificationMessage>();
        public DbSet<OrderMessage> OrderMessage => Set<OrderMessage>();
    }
}
