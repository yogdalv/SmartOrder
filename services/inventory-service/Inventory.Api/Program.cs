using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using MassTransit;
//using Serilog;
using Inventory.Infrastructure;
using Inventory.Application.Consumers;
using Shared.Messaging;

namespace Inventory.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
           // builder.Host.UseSerilog((ctx, lc) => lc.WriteTo.Console());

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var rabbit = builder.Configuration.GetSection("RabbitMQ");

            var host = rabbit["Host"] ?? "localhost";
            var port = rabbit["Port"] ?? "5672";
            var user = rabbit["Username"] ?? "guest";
            var pass = rabbit["Password"] ?? "guest";
            var vhost = rabbit["VirtualHost"] ?? "/";

            builder.Services.AddDbContext<InventoryDbContext>(opt =>
                opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<OrderCreatedConsumer>();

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
                        e.ConfigureConsumer<OrderCreatedConsumer>(context);
                    });
                });
            });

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

            app.Run();
        }
    }
}
