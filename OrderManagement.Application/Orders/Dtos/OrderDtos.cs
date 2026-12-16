using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Orders.Dtos;

public sealed record OrderItemDto(int Id, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

public sealed record OrderDto(
    int Id,
    string OrderNumber,
    string CustomerName,
    string CustomerEmail,
    string? ShippingAddress,
    DateTime OrderDateUtc,
    OrderStatus Status,
    decimal TotalAmount,
    IReadOnlyList<OrderItemDto> Items,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

/// <summary>Lighter shape used by the list endpoint.</summary>
public sealed record OrderSummaryDto(
    int Id,
    string OrderNumber,
    string CustomerName,
    DateTime OrderDateUtc,
    OrderStatus Status,
    decimal TotalAmount,
    int ItemCount);

public sealed record OrderItemRequest(string ProductName, int Quantity, decimal UnitPrice);

public sealed record CreateOrderRequest(
    string CustomerName,
    string CustomerEmail,
    string? ShippingAddress,
    IReadOnlyList<OrderItemRequest> Items);

public sealed record UpdateOrderRequest(
    string CustomerName,
    string CustomerEmail,
    string? ShippingAddress,
    OrderStatus Status,
    IReadOnlyList<OrderItemRequest> Items);
