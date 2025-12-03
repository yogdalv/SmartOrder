using MassTransit;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.DependencyInjection;
//using Serilog;
using Order.Infrastructure;
using Shared.Messaging;
namespace Order.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

    //        builder.Host.UseSerilog((ctx, lc) => lc
    //.WriteTo.Console()
    //.WriteTo.Seq(builder.Configuration.GetValue<string>("Seq__Url") ?? "http://seq:80"));

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // need to change this to in memory db
            builder.Services.AddDbContext<OrderDbContext>(o =>
                        o.UseInMemoryDatabase("OrderDb"));

            //builder.Services.AddDbContext<OrderDbContext>(opt =>
            //    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // -------------------------------
            // 1️ Shared Messaging (Publisher + Base Config)
            // -------------------------------
            builder.Services.AddMessaging(builder.Configuration);

            // -------------------------------
            // 2️ Order Service specific Consumer
            // -------------------------------
            //builder.Services.AddMassTransit(x =>
            //{
            //    x.AddConsumer<OrderCreatedConsumer>();

            //    x.UsingRabbitMq((context, cfg) =>
            //    {
            //        cfg.ReceiveEndpoint("order-created-queue", e =>
            //        {
            //            e.ConfigureConsumer<OrderCreatedConsumer>(context);
            //        });
            //    });
            //});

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
