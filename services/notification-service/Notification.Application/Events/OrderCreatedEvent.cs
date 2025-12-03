using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Application.Events
{
    public record OrderCreatedEvent(Guid OrderId, string UserEmail, decimal Amount);
}
