using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Orders.Dtos;
using OrderManagement.Domain.Enums;
using OrderManagement.Infrastructure.Persistence;
using OrderManagement.Infrastructure.Repositories;

namespace OrderManagement.Tests.Infrastructure;

/// <summary>Runs the list query against the EF in-memory provider, using the 5 seeded orders.</summary>
public class OrderRepositoryTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly OrderRepository _repository;

    public OrderRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated(); // applies HasData seed
        _repository = new OrderRepository(_db);
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task GetPagedAsync_PagesResults_AndReportsTotal()
    {
        var (items, total) = await _repository.GetPagedAsync(new OrderQueryParameters { Page = 2, PageSize = 2 });

        Assert.Equal(5, total);
        Assert.Equal(2, items.Count);
    }

    [Fact]
    public async Task GetPagedAsync_FiltersBySearchAndStatus()
    {
        var (items, total) = await _repository.GetPagedAsync(new OrderQueryParameters { Search = "alice", Status = OrderStatus.Pending });

        Assert.Equal(1, total);
        Assert.Equal("ORD-20260214-J1K2L3", Assert.Single(items).OrderNumber);
    }

    [Fact]
    public async Task GetPagedAsync_SortsByTotalAscending_AndFiltersByAmount()
    {
        var (items, _) = await _repository.GetPagedAsync(new OrderQueryParameters
        {
            MinTotal = 50m,
            MaxTotal = 500m,
            SortBy = "total",
            Descending = false,
        });

        Assert.Equal([59.98m, 89.50m, 249.00m, 499.00m], items.Select(o => o.TotalAmount));
    }

    [Fact]
    public async Task GetByIdAsync_LoadsItems()
    {
        var order = await _repository.GetByIdAsync(1);

        Assert.NotNull(order);
        Assert.Equal(3, order.Items.Count);
    }
}
