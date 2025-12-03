using Inventory.Application.Consumers;
using Inventory.Domain.Entities;

//using Serilog;
using Inventory.Infrastructure;
using Inventory.Infrastructure.Persistence;
using Inventory.Infrastructure.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;

namespace Inventory.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
           // builder.Host.UseSerilog((ctx, lc) => lc.WriteTo.Console());

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // need to change this to in memory db
builder.Services.AddDbContext<ProductDbContext>(o =>
            o.UseInMemoryDatabase("InventoryDb"));
            
            // sql server version
            //builder.Services.AddDbContext<ProductDbContext>(o =>
            //o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IProductRepository, ProductRepository>();

            var rabbit = builder.Configuration.GetSection("RabbitMQ");

            var host = rabbit["Host"] ?? "localhost";
            var port = rabbit["Port"] ?? "5672";
            var user = rabbit["Username"] ?? "guest";
            var pass = rabbit["Password"] ?? "guest";
            var vhost = rabbit["VirtualHost"] ?? "/";

            //builder.Services.AddDbContext<InventoryDbContext>(opt =>
            //    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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


            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
                await ProductDbSeed.SeedAsync(db);
            }

            app.MapGet("/products", async (IProductRepository repo) => await repo.GetAllAsync());

            app.Run();
        }
    }
}
