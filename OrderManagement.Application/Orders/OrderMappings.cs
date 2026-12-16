using OrderManagement.Application.Orders.Dtos;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Orders;

public static class OrderMappings
{
    public static OrderDto ToDto(this Order order) => new(
        order.Id,
        order.OrderNumber,
        order.CustomerName,
        order.CustomerEmail,
        order.ShippingAddress,
        order.OrderDateUtc,
        order.Status,
        order.TotalAmount,
        order.Items.Select(i => new OrderItemDto(i.Id, i.ProductName, i.Quantity, i.UnitPrice, i.LineTotal)).ToList(),
        order.CreatedAtUtc,
        order.UpdatedAtUtc);

    public static OrderSummaryDto ToSummaryDto(this Order order) => new(
        order.Id,
        order.OrderNumber,
        order.CustomerName,
        order.OrderDateUtc,
        order.Status,
        order.TotalAmount,
        order.Items.Count);
}
