using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Orders.Dtos;

/// <summary>Paging, filtering and sorting options for GET /api/orders.</summary>
public sealed class OrderQueryParameters
{
    public const int MaxPageSize = 100;

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    /// <summary>Matches order number, customer name or customer email (contains).</summary>
    public string? Search { get; set; }
    public OrderStatus? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public decimal? MinTotal { get; set; }
    public decimal? MaxTotal { get; set; }

    /// <summary>orderDate (default), total, customerName or orderNumber.</summary>
    public string? SortBy { get; set; }
    public bool Descending { get; set; } = true;
}
