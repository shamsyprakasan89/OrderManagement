using OrderManagement.Application.Orders.Dtos;
using OrderManagement.Application.Orders.Validators;

namespace OrderManagement.Tests.Application;

public class ValidatorTests
{
    [Fact]
    public void CreateOrder_ValidRequest_Passes()
    {
        var request = new CreateOrderRequest("Alice", "alice@example.com", "1 Main St", [new OrderItemRequest("Pen", 2, 1.5m)]);

        var result = new CreateOrderRequestValidator().Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateOrder_InvalidRequest_ReportsEachProblem()
    {
        var request = new CreateOrderRequest("", "not-an-email", null, [new OrderItemRequest("", 0, -1m)]);

        var result = new CreateOrderRequestValidator().Validate(request);

        var failed = result.Errors.Select(e => e.PropertyName).ToHashSet();
        Assert.Contains("CustomerName", failed);
        Assert.Contains("CustomerEmail", failed);
        Assert.Contains("Items[0].ProductName", failed);
        Assert.Contains("Items[0].Quantity", failed);
        Assert.Contains("Items[0].UnitPrice", failed);
    }

    [Fact]
    public void CreateOrder_WithNoItems_Fails()
    {
        var request = new CreateOrderRequest("Alice", "alice@example.com", null, []);

        var result = new CreateOrderRequestValidator().Validate(request);

        Assert.Contains(result.Errors, e => e.PropertyName == "Items");
    }

    [Theory]
    [InlineData(0, 10, null)]
    [InlineData(1, 101, null)]
    [InlineData(1, 10, "price")]
    public void QueryParameters_OutOfRange_Fail(int page, int pageSize, string? sortBy)
    {
        var query = new OrderQueryParameters { Page = page, PageSize = pageSize, SortBy = sortBy };

        Assert.False(new OrderQueryParametersValidator().Validate(query).IsValid);
    }

    [Fact]
    public void QueryParameters_ToDateBeforeFromDate_Fails()
    {
        var query = new OrderQueryParameters { FromDate = new DateTime(2026, 2, 1), ToDate = new DateTime(2026, 1, 1) };

        Assert.False(new OrderQueryParametersValidator().Validate(query).IsValid);
    }
}
