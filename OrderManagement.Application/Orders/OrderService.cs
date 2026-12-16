using FluentValidation;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Abstractions;
using OrderManagement.Application.Common;
using OrderManagement.Application.Orders.Dtos;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Orders;

public sealed class OrderService(
    IOrderRepository repository,
    IValidator<CreateOrderRequest> createValidator,
    IValidator<UpdateOrderRequest> updateValidator,
    IValidator<OrderQueryParameters> queryValidator,
    TimeProvider timeProvider,
    ILogger<OrderService> logger) : IOrderService
{
    public async Task<PagedResult<OrderSummaryDto>> GetOrdersAsync(OrderQueryParameters query, CancellationToken cancellationToken = default)
    {
        await queryValidator.ValidateAndThrowAsync(query, cancellationToken);

        var (items, total) = await repository.GetPagedAsync(query, cancellationToken);
        return new PagedResult<OrderSummaryDto>(items.Select(o => o.ToSummaryDto()).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<OrderDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await repository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException(nameof(Order), id);
        return order.ToDto();
    }

    public async Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var order = new Order(GenerateOrderNumber(now), request.CustomerName.Trim(), request.CustomerEmail.Trim(),
            request.ShippingAddress?.Trim(), now);

        foreach (var item in request.Items)
        {
            order.AddItem(item.ProductName.Trim(), item.Quantity, item.UnitPrice);
        }

        await repository.AddAsync(order, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Created order {OrderNumber} (id {OrderId}) with total {Total}", order.OrderNumber, order.Id, order.TotalAmount);
        return order.ToDto();
    }

    public async Task<OrderDto> UpdateAsync(int id, UpdateOrderRequest request, CancellationToken cancellationToken = default)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var order = await repository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException(nameof(Order), id);

        order.UpdateCustomer(request.CustomerName.Trim(), request.CustomerEmail.Trim(), request.ShippingAddress?.Trim());
        order.ReplaceItems(request.Items.Select(i => (i.ProductName.Trim(), i.Quantity, i.UnitPrice)));
        order.ChangeStatus(request.Status);

        await repository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Updated order {OrderId}; status {Status}", order.Id, order.Status);
        return order.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await repository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException(nameof(Order), id);

        repository.Remove(order);
        await repository.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Deleted order {OrderId} ({OrderNumber})", order.Id, order.OrderNumber);
    }

    private static string GenerateOrderNumber(DateTime now) =>
        $"ORD-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
}
