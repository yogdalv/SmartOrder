using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notification.Application.Events;
using Notification.Application.Handlers;
using Notification.Domain.Repositories;
using Notification.Infrastructure.Persistence;
using Notification.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MassTransit.MessageHeaders;

namespace Notification.Infrastructure.Extensions
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddNotificationInfrastructure(this IServiceCollection services, IConfiguration config)
        {

            // need to change this to in memory db
            services.AddDbContext<NotificationDbContext>(o =>
                        o.UseInMemoryDatabase("NotificationDb"));

            //services.AddDbContext<NotificationDbContext>(o =>
            //    o.UseSqlServer(config.GetConnectionString("DefaultConnection")));

            services.AddScoped<INotificationRepository, NotificationRepository>();

            //services.AddMassTransit(x =>
            //{
            //    x.AddConsumer<OrderCreatedHandler>();

            //    x.UsingRabbitMq((context, cfg) =>
            //    {
            //        cfg.Host(config["RabbitMq:Host"], h =>
            //        {
            //            h.Username(config["RabbitMq:User"]);
            //            h.Password(config["RabbitMq:Pass"]);
            //        });

            //        cfg.ReceiveEndpoint("order-created-notifications", e =>
            //        {
            //            e.ConfigureConsumer<OrderCreatedHandler>(context);
            //        });
            //    });
            //});

            var rabbit = config.GetSection("RabbitMQ");

            var host = rabbit["Host"] ?? "localhost";
            var port = rabbit["Port"] ?? "5672";
            var user = rabbit["Username"] ?? "guest";
            var pass = rabbit["Password"] ?? "guest";
            var vhost = rabbit["VirtualHost"] ?? "/";

            services.AddMassTransit(x =>
            {
                x.AddConsumer<OrderCreatedHandler>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    //cfg.Host(builder.Configuration.GetValue<string>("RabbitMQ__Host") ?? "rabbitmq");
                    cfg.Host(new Uri($"rabbitmq://{host}:{port}{vhost}"), h =>
                    {
                        h.Username(user);
                        h.Password(pass);
                    });
                    cfg.ReceiveEndpoint("order-created-queue", e =>
                    {
                        e.ConfigureConsumer<OrderCreatedHandler>(context);
                    });
                });
            });

            return services;
        }
    }
}
