using OrderManagement.Application.Common;
using OrderManagement.Application.Orders.Dtos;

namespace OrderManagement.Application.Orders;

public interface IOrderService
{
    Task<PagedResult<OrderSummaryDto>> GetOrdersAsync(OrderQueryParameters query, CancellationToken cancellationToken = default);
    Task<OrderDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<OrderDto> UpdateAsync(int id, UpdateOrderRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
