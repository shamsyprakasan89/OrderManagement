using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Abstractions;
using OrderManagement.Application.Orders.Dtos;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.Infrastructure.Repositories;

public sealed class OrderRepository(AppDbContext db) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<(IReadOnlyList<Order> Items, int TotalCount)> GetPagedAsync(OrderQueryParameters query, CancellationToken cancellationToken = default)
    {
        IQueryable<Order> orders = db.Orders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            orders = orders.Where(o => o.OrderNumber.Contains(term) || o.CustomerName.Contains(term) || o.CustomerEmail.Contains(term));
        }

        if (query.Status.HasValue) orders = orders.Where(o => o.Status == query.Status.Value);
        if (query.FromDate.HasValue) orders = orders.Where(o => o.OrderDateUtc >= query.FromDate.Value);
        if (query.ToDate.HasValue) orders = orders.Where(o => o.OrderDateUtc <= query.ToDate.Value);
        if (query.MinTotal.HasValue) orders = orders.Where(o => o.TotalAmount >= query.MinTotal.Value);
        if (query.MaxTotal.HasValue) orders = orders.Where(o => o.TotalAmount <= query.MaxTotal.Value);

        var total = await orders.CountAsync(cancellationToken);

        orders = (query.SortBy?.ToLowerInvariant(), query.Descending) switch
        {
            ("total", true) => orders.OrderByDescending(o => o.TotalAmount),
            ("total", false) => orders.OrderBy(o => o.TotalAmount),
            ("customername", true) => orders.OrderByDescending(o => o.CustomerName),
            ("customername", false) => orders.OrderBy(o => o.CustomerName),
            ("ordernumber", true) => orders.OrderByDescending(o => o.OrderNumber),
            ("ordernumber", false) => orders.OrderBy(o => o.OrderNumber),
            (_, true) => orders.OrderByDescending(o => o.OrderDateUtc),
            (_, false) => orders.OrderBy(o => o.OrderDateUtc),
        };

        var page = await ((IOrderedQueryable<Order>)orders).ThenBy(o => o.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Include(o => o.Items)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        return (page, total);
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default) =>
        await db.Orders.AddAsync(order, cancellationToken);

    public void Remove(Order order) => db.Orders.Remove(order);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}
