using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Messaging
{
    public static class ServiceCollectionExtensions
    {
        public static void AddMessaging(this IServiceCollection services, IConfiguration config)
        {
            //var rabbit = config.GetValue<string>("RabbitMQ__Host") ?? "rabbitmq";


            var rabbit = config.GetSection("RabbitMQ");

            var host = rabbit["Host"] ?? "localhost";
            var port = int.Parse(rabbit["Port"] ?? "5672");
            var user = rabbit["Username"] ?? "guest";
            var pass = rabbit["Password"] ?? "guest";
            var vhost = rabbit["VirtualHost"] ?? "/";

            //var rabbit = config.GetSection("RabbitMQ:Host").Value ?? "rabbitmq";
            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((ctx, cfg) =>
                {
                    //cfg.Host(rabbit, "/", h => { });
                    // MassTransit 8 syntax
                    cfg.Host(new Uri($"rabbitmq://{host}:{port}{vhost}"), h =>
                    {
                        h.Username(user);
                        h.Password(pass);
                    });
                });
            });
        }
    }
}
