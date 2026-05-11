using System;
using Ecommerce.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Data;

public class EcommerceDbContext : DbContext
{
    public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Decimal precision
        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasPrecision(18, 2);

        // Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics", Description = "Gadgets and devices", CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Category { Id = 2, Name = "Clothing", Description = "Men and women apparel", CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Category { Id = 3, Name = "Books", Description = "Fiction and non-fiction books", CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) }
        );

        // Products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Price = 999.99m, Description = "High performance laptop", CategoryId = 1, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Product { Id = 2, Name = "Smartphone", Price = 699.99m, Description = "Latest model smartphone", CategoryId = 1, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Product { Id = 3, Name = "Headphones", Price = 149.99m, Description = "Noise cancelling headphones", CategoryId = 1, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Product { Id = 4, Name = "T-Shirt", Price = 19.99m, Description = "100% cotton t-shirt", CategoryId = 2, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Product { Id = 5, Name = "Jeans", Price = 49.99m, Description = "Slim fit jeans", CategoryId = 2, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Product { Id = 6, Name = "C# in Depth", Price = 39.99m, Description = "Advanced C# programming book", CategoryId = 3, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
            new Product { Id = 7, Name = "Clean Code", Price = 34.99m, Description = "Writing maintainable code", CategoryId = 3, CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) }
        );

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<OrderItem>().HasData(
            // Order 1
            new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 999.99m },
            new OrderItem { Id = 2, OrderId = 1, ProductId = 2, Quantity = 1, UnitPrice = 699.99m },

            // Order 2
            new OrderItem { Id = 3, OrderId = 2, ProductId = 4, Quantity = 1, UnitPrice = 19.99m },
            new OrderItem { Id = 4, OrderId = 2, ProductId = 5, Quantity = 1, UnitPrice = 49.99m },

            // Order 3
            new OrderItem { Id = 5, OrderId = 3, ProductId = 6, Quantity = 1, UnitPrice = 39.99m },
            new OrderItem { Id = 6, OrderId = 3, ProductId = 7, Quantity = 1, UnitPrice = 34.99m }
        );

        // Orders
        modelBuilder.Entity<Order>().HasData(
        new Order { Id = 1, TotalAmount = 1699.98m, CreatedAt = new DateTime(2024, 1, 5) },
        new Order { Id = 2, TotalAmount = 69.98m, CreatedAt = new DateTime(2024, 1, 6) },
        new Order { Id = 3, TotalAmount = 74.98m, CreatedAt = new DateTime(2024, 1, 7) }
    );

        base.OnModelCreating(modelBuilder);
    }


}
