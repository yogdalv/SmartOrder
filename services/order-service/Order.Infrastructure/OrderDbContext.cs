using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Order.Domain.Entities;

namespace Order.Infrastructure
{
    public class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

        public DbSet<Order.Domain.Entities.Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Order.Domain.Entities.Order>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasMany(x => x.Items).WithOne().HasForeignKey("OrderId");
            });
            modelBuilder.Entity<OrderItem>(b => { b.HasKey(x => x.Id); });
        }
    }
}
