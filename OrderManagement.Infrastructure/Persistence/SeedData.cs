using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Infrastructure.Persistence;

/// <summary>
/// Static sample orders, written into the migration with HasData so every
/// environment starts with the same rows. Users are seeded at runtime by
/// <see cref="DbInitializer"/> because their password hashes are salted.
/// </summary>
internal static class SeedData
{
    private static readonly DateTime Seeded = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>().HasData(
            Order(1, "ORD-20260105-A1B2C3", "Alice Johnson", "alice@example.com", "12 Market St, Springfield", new DateTime(2026, 1, 5, 9, 30, 0, DateTimeKind.Utc), OrderStatus.Delivered, 1349.97m),
            Order(2, "ORD-20260112-D4E5F6", "Bob Smith", "bob@example.com", "48 Oak Ave, Riverton", new DateTime(2026, 1, 12, 14, 0, 0, DateTimeKind.Utc), OrderStatus.Shipped, 89.50m),
            Order(3, "ORD-20260201-G7H8I9", "Carla Gomez", "carla@example.com", "7 Pine Rd, Lakeside", new DateTime(2026, 2, 1, 11, 15, 0, DateTimeKind.Utc), OrderStatus.Processing, 249.00m),
            Order(4, "ORD-20260214-J1K2L3", "Alice Johnson", "alice@example.com", "12 Market St, Springfield", new DateTime(2026, 2, 14, 16, 45, 0, DateTimeKind.Utc), OrderStatus.Pending, 59.98m),
            Order(5, "ORD-20260220-M4N5O6", "David Lee", "david@example.com", null, new DateTime(2026, 2, 20, 8, 5, 0, DateTimeKind.Utc), OrderStatus.Cancelled, 499.00m));

        modelBuilder.Entity<OrderItem>().HasData(
            Item(1, 1, "Laptop 14\"", 1, 1199.99m),
            Item(2, 1, "Wireless Mouse", 2, 24.99m),
            Item(3, 1, "USB-C Dock", 1, 99.99m),
            Item(4, 2, "Mechanical Keyboard", 1, 89.50m),
            Item(5, 3, "27\" Monitor", 1, 249.00m),
            Item(6, 4, "HDMI Cable", 2, 14.99m),
            Item(7, 4, "Laptop Stand", 1, 30.00m),
            Item(8, 5, "Office Chair", 1, 499.00m));
    }

    private static object Order(int id, string number, string name, string email, string? address, DateTime date, OrderStatus status, decimal total) => new
    {
        Id = id,
        OrderNumber = number,
        CustomerName = name,
        CustomerEmail = email,
        ShippingAddress = address,
        OrderDateUtc = date,
        Status = status,
        TotalAmount = total,
        CreatedAtUtc = Seeded,
        UpdatedAtUtc = (DateTime?)null
    };

    private static object Item(int id, int orderId, string product, int qty, decimal price) => new
    {
        Id = id,
        OrderId = orderId,
        ProductName = product,
        Quantity = qty,
        UnitPrice = price
    };
}
