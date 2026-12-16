using FluentValidation;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using OrderManagement.Application.Abstractions;
using OrderManagement.Application.Common;
using OrderManagement.Application.Orders;
using OrderManagement.Application.Orders.Dtos;
using OrderManagement.Application.Orders.Validators;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Tests.Application;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repository = new();

    private OrderService CreateService() => new(
        _repository.Object,
        new CreateOrderRequestValidator(),
        new UpdateOrderRequestValidator(),
        new OrderQueryParametersValidator(),
        TimeProvider.System,
        NullLogger<OrderService>.Instance);

    private static Order ExistingOrder(OrderStatus status = OrderStatus.Pending)
    {
        var order = new Order("ORD-1", "Alice", "alice@example.com", null, DateTime.UtcNow);
        order.AddItem("Pen", 1, 2m);
        order.ChangeStatus(status);
        return order;
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_SavesOrderAndReturnsDto()
    {
        var request = new CreateOrderRequest("Alice", "alice@example.com", null,
            [new OrderItemRequest("Pen", 2, 1.50m), new OrderItemRequest("Ink", 1, 3m)]);

        var result = await CreateService().CreateAsync(request);

        Assert.Equal(6.00m, result.TotalAmount);
        Assert.Equal(OrderStatus.Pending, result.Status);
        Assert.StartsWith("ORD-", result.OrderNumber);
        _repository.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_InvalidRequest_ThrowsValidationException_AndSavesNothing()
    {
        var request = new CreateOrderRequest("", "bad", null, []);

        await Assert.ThrowsAsync<ValidationException>(() => CreateService().CreateAsync(request));

        _repository.Verify(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_MissingOrder_ThrowsNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync((Order?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => CreateService().GetByIdAsync(42));
    }

    [Fact]
    public async Task UpdateAsync_ChangesItemsAndStatus()
    {
        var order = ExistingOrder();
        _repository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(order);
        var request = new UpdateOrderRequest("Alice B", "alice@example.com", "2 Main St", OrderStatus.Processing,
            [new OrderItemRequest("Desk", 1, 150m)]);

        var result = await CreateService().UpdateAsync(1, request);

        Assert.Equal("Alice B", result.CustomerName);
        Assert.Equal(OrderStatus.Processing, result.Status);
        Assert.Equal(150m, result.TotalAmount);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_CancelledOrder_ThrowsDomainException_AndSavesNothing()
    {
        _repository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(ExistingOrder(OrderStatus.Cancelled));
        var request = new UpdateOrderRequest("Alice", "alice@example.com", null, OrderStatus.Cancelled,
            [new OrderItemRequest("Pen", 1, 2m)]);

        await Assert.ThrowsAsync<DomainException>(() => CreateService().UpdateAsync(1, request));
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_ExistingOrder_RemovesAndSaves()
    {
        var order = ExistingOrder();
        _repository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        await CreateService().DeleteAsync(1);

        _repository.Verify(r => r.Remove(order), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetOrdersAsync_ReturnsPagingMetadata()
    {
        var query = new OrderQueryParameters { Page = 2, PageSize = 2 };
        _repository.Setup(r => r.GetPagedAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync(([ExistingOrder(), ExistingOrder()], 5));

        var result = await CreateService().GetOrdersAsync(query);

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasPreviousPage);
        Assert.True(result.HasNextPage);
    }
}
