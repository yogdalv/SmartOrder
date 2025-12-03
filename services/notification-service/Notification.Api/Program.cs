using MassTransit;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notification.Application.Consumers;
using Notification.Application.Handlers;
using Notification.Domain.Repositories;
using Notification.Infrastructure.Extensions;
using Notification.Infrastructure.Persistence;
using Notification.Infrastructure.Repositories;
//using Serilog;
namespace Notification.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

            builder.Services.AddDbContext<NotificationDbContext>(o =>
                  o.UseInMemoryDatabase("NotificationDb"));

            // Add services to the container.

            // builder.Host.UseSerilog((ctx, lc) => lc.WriteTo.Console());
            // different notification infrastructure registration
             // builder.Services.AddNotificationInfrastructure(builder.Configuration);

            var rabbit = builder.Configuration.GetSection("RabbitMQ");

            var host = rabbit["Host"] ?? "localhost";
            var port = rabbit["Port"] ?? "5672";
            var user = rabbit["Username"] ?? "guest";
            var pass = rabbit["Password"] ?? "guest";
            var vhost = rabbit["VirtualHost"] ?? "/";

            // Order notification specific Consumer
            //builder.Services.AddMassTransit(x =>
            //{
            //    x.AddConsumer<OrderNotificationConsumer>();
            //    //x.UsingRabbitMq((context, cfg) =>
            //    //{
            //    //    cfg.Host(builder.Configuration.GetValue<string>("RabbitMQ__Host") ?? "rabbitmq");
            //    //    cfg.ReceiveEndpoint("order-notification-queue", e => { e.ConfigureConsumer<OrderNotificationConsumer>(context); });
            //    //});

            //    x.UsingRabbitMq((context, cfg) =>
            //    {
            //        //cfg.Host(builder.Configuration.GetValue<string>("RabbitMQ__Host") ?? "rabbitmq");
            //        cfg.Host(new Uri($"rabbitmq://{host}:{port}{vhost}"), h =>
            //        {
            //            h.Username(user);
            //            h.Password(pass);
            //        });
            //        cfg.ReceiveEndpoint("order-notification-queue", e =>
            //        {
            //            e.ConfigureConsumer<OrderNotificationConsumer>(context);
            //        });
            //    });
            //});

            // 2️ Order created specific Consumer
            // -------------------------------
            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<OrderNotificationConsumer>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(new Uri($"rabbitmq://{host}:{port}{vhost}"), h =>
                    {
                        h.Username(user);
                        h.Password(pass);
                    });
                    cfg.ReceiveEndpoint("order-created-queue", e =>
                    {
                        e.ConfigureConsumer<OrderNotificationConsumer>(context);
                    });
                });
            });

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();
            app.MapGet("/health", () => Results.Ok("Notification running"));

            app.Run();
        }
    }
}
