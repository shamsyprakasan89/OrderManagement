using OrderManagement.Domain.Common;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.Entities;

public class Order : BaseEntity
{
    private readonly List<OrderItem> _items = [];

    // Required by EF Core.
    private Order() { }

    public Order(string orderNumber, string customerName, string customerEmail, string? shippingAddress, DateTime orderDateUtc)
    {
        OrderNumber = orderNumber;
        CustomerName = customerName;
        CustomerEmail = customerEmail;
        ShippingAddress = shippingAddress;
        OrderDateUtc = orderDateUtc;
        Status = OrderStatus.Pending;
    }

    public string OrderNumber { get; private set; } = string.Empty;
    public string CustomerName { get; private set; } = string.Empty;
    public string CustomerEmail { get; private set; } = string.Empty;
    public string? ShippingAddress { get; private set; }
    public DateTime OrderDateUtc { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal TotalAmount { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public bool IsLocked => Status is OrderStatus.Delivered or OrderStatus.Cancelled;

    public void UpdateCustomer(string customerName, string customerEmail, string? shippingAddress)
    {
        EnsureEditable();
        CustomerName = customerName;
        CustomerEmail = customerEmail;
        ShippingAddress = shippingAddress;
    }

    public void AddItem(string productName, int quantity, decimal unitPrice)
    {
        EnsureEditable();
        if (quantity <= 0) throw new DomainException("Quantity must be greater than zero.");
        if (unitPrice < 0) throw new DomainException("Unit price cannot be negative.");

        _items.Add(new OrderItem(productName, quantity, unitPrice));
        RecalculateTotal();
    }

    public void ReplaceItems(IEnumerable<(string ProductName, int Quantity, decimal UnitPrice)> items)
    {
        EnsureEditable();
        _items.Clear();
        foreach (var (name, qty, price) in items)
        {
            AddItem(name, qty, price);
        }
        RecalculateTotal();
    }

    public void ChangeStatus(OrderStatus newStatus)
    {
        if (newStatus == Status) return;
        if (IsLocked)
            throw new DomainException($"Order {OrderNumber} is {Status} and its status can no longer change.");
        if (newStatus < Status && newStatus != OrderStatus.Cancelled)
            throw new DomainException($"Order status cannot move back from {Status} to {newStatus}.");

        Status = newStatus;
    }

    private void RecalculateTotal() => TotalAmount = _items.Sum(i => i.LineTotal);

    private void EnsureEditable()
    {
        if (IsLocked)
            throw new DomainException($"Order {OrderNumber} is {Status} and cannot be modified.");
    }
}
