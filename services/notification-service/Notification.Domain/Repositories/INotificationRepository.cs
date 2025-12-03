using Notification.Domain.Entities;
using Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Domain.Repositories
{
    public interface INotificationRepository
    {
        Task SaveAsync(NotificationMessage msg);
        Task<List<NotificationMessage>> GetAllAsync();

        Task SaveMessageAsync(OrderMessage msg);
        Task<List<OrderMessage>> GetAllMessageAsync();
    }
}
