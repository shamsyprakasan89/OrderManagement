using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Tests.Domain;

public class OrderTests
{
    private static Order NewOrder() =>
        new("ORD-1", "Alice", "alice@example.com", null, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));

    [Fact]
    public void AddItem_RecalculatesTotal()
    {
        var order = NewOrder();

        order.AddItem("Pen", 3, 1.50m);
        order.AddItem("Notebook", 2, 4.25m);

        Assert.Equal(13.00m, order.TotalAmount);
        Assert.Equal(2, order.Items.Count);
    }

    [Fact]
    public void ReplaceItems_ReplacesExistingItemsAndTotal()
    {
        var order = NewOrder();
        order.AddItem("Pen", 1, 1m);

        order.ReplaceItems([("Desk", 1, 200m)]);

        var item = Assert.Single(order.Items);
        Assert.Equal("Desk", item.ProductName);
        Assert.Equal(200m, order.TotalAmount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void AddItem_WithNonPositiveQuantity_Throws(int quantity)
    {
        var order = NewOrder();
        Assert.Throws<DomainException>(() => order.AddItem("Pen", quantity, 1m));
    }

    [Fact]
    public void DeliveredOrder_CannotBeModified()
    {
        var order = NewOrder();
        order.ChangeStatus(OrderStatus.Delivered);

        Assert.Throws<DomainException>(() => order.AddItem("Pen", 1, 1m));
        Assert.Throws<DomainException>(() => order.ChangeStatus(OrderStatus.Cancelled));
    }

    [Fact]
    public void ChangeStatus_CannotMoveBackwards_ButCanCancel()
    {
        var order = NewOrder();
        order.ChangeStatus(OrderStatus.Shipped);

        Assert.Throws<DomainException>(() => order.ChangeStatus(OrderStatus.Pending));

        order.ChangeStatus(OrderStatus.Cancelled);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }
}
