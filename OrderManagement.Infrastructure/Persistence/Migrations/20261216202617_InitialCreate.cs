using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OrderManagement.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261216202617_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrderNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                CustomerName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                CustomerEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                ShippingAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                OrderDateUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                TotalAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "OrderItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OrderId = table.Column<int>(type: "int", nullable: false),
                ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_OrderItems_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Orders",
            columns: new[] { "Id", "CreatedAtUtc", "CustomerEmail", "CustomerName", "OrderDateUtc", "OrderNumber", "ShippingAddress", "Status", "TotalAmount", "UpdatedAtUtc" },
            values: new object[,]
            {
                { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "alice@example.com", "Alice Johnson", new DateTime(2026, 1, 5, 9, 30, 0, 0, DateTimeKind.Utc), "ORD-20260105-A1B2C3", "12 Market St, Springfield", "Delivered", 1349.97m, null },
                { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "bob@example.com", "Bob Smith", new DateTime(2026, 1, 12, 14, 0, 0, 0, DateTimeKind.Utc), "ORD-20260112-D4E5F6", "48 Oak Ave, Riverton", "Shipped", 89.50m, null },
                { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "carla@example.com", "Carla Gomez", new DateTime(2026, 2, 1, 11, 15, 0, 0, DateTimeKind.Utc), "ORD-20260201-G7H8I9", "7 Pine Rd, Lakeside", "Processing", 249.00m, null },
                { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "alice@example.com", "Alice Johnson", new DateTime(2026, 2, 14, 16, 45, 0, 0, DateTimeKind.Utc), "ORD-20260214-J1K2L3", "12 Market St, Springfield", "Pending", 59.98m, null },
                { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "david@example.com", "David Lee", new DateTime(2026, 2, 20, 8, 5, 0, 0, DateTimeKind.Utc), "ORD-20260220-M4N5O6", null, "Cancelled", 499.00m, null }
            });

        migrationBuilder.InsertData(
            table: "OrderItems",
            columns: new[] { "Id", "OrderId", "ProductName", "Quantity", "UnitPrice" },
            values: new object[,]
            {
                { 1, 1, "Laptop 14\"", 1, 1199.99m },
                { 2, 1, "Wireless Mouse", 2, 24.99m },
                { 3, 1, "USB-C Dock", 1, 99.99m },
                { 4, 2, "Mechanical Keyboard", 1, 89.50m },
                { 5, 3, "27\" Monitor", 1, 249.00m },
                { 6, 4, "HDMI Cable", 2, 14.99m },
                { 7, 4, "Laptop Stand", 1, 30.00m },
                { 8, 5, "Office Chair", 1, 499.00m }
            });

        migrationBuilder.CreateIndex(
            name: "IX_OrderItems_OrderId",
            table: "OrderItems",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_CustomerName",
            table: "Orders",
            column: "CustomerName");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_OrderDateUtc",
            table: "Orders",
            column: "OrderDateUtc");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_OrderNumber",
            table: "Orders",
            column: "OrderNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Orders_Status",
            table: "Orders",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrderItems");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Orders");
    }
}
