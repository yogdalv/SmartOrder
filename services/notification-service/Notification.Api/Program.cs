using MassTransit;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Notification.Application.Consumers;
//using Serilog;
namespace Notification.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // builder.Host.UseSerilog((ctx, lc) => lc.WriteTo.Console());

            var rabbit = builder.Configuration.GetSection("RabbitMQ");

            var host = rabbit["Host"] ?? "localhost";
            var port = rabbit["Port"] ?? "5672";
            var user = rabbit["Username"] ?? "guest";
            var pass = rabbit["Password"] ?? "guest";
            var vhost = rabbit["VirtualHost"] ?? "/";

            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<OrderNotificationConsumer>();
                //x.UsingRabbitMq((context, cfg) =>
                //{
                //    cfg.Host(builder.Configuration.GetValue<string>("RabbitMQ__Host") ?? "rabbitmq");
                //    cfg.ReceiveEndpoint("order-notification-queue", e => { e.ConfigureConsumer<OrderNotificationConsumer>(context); });
                //});

                x.UsingRabbitMq((context, cfg) =>
                {
                    //cfg.Host(builder.Configuration.GetValue<string>("RabbitMQ__Host") ?? "rabbitmq");
                    cfg.Host(new Uri($"rabbitmq://{host}:{port}{vhost}"), h =>
                    {
                        h.Username(user);
                        h.Password(pass);
                    });
                    cfg.ReceiveEndpoint("order-notification-queue", e =>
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
