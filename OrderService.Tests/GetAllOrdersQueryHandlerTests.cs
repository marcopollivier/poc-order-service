using OrderService.Commands;
using OrderService.Handlers;
using OrderService.Models;
using OrderService.Queries;

namespace OrderService.Tests;

public class GetAllOrdersQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnAllOrders()
    {
        // Arrange
        var createHandler = new CreateOrderCommandHandler();
        var initialCount = CreateOrderCommandHandler.Orders.Count;

        await createHandler.Handle(new CreateOrderCommand
        {
            CustomerName = "Customer A",
            Product = "Product A",
            Quantity = 1,
            Total = 10.00m
        }, CancellationToken.None);

        await createHandler.Handle(new CreateOrderCommand
        {
            CustomerName = "Customer B",
            Product = "Product B",
            Quantity = 2,
            Total = 20.00m
        }, CancellationToken.None);

        var queryHandler = new GetAllOrdersQueryHandler();
        var query = new GetAllOrdersQuery();

        // Act
        var result = await queryHandler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Count >= initialCount + 2);
    }
}
