using OrderService.Commands;
using OrderService.Handlers;
using OrderService.Models;
using OrderService.Queries;

namespace OrderService.Tests;

public class GetOrderByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnOrder_WhenOrderExists()
    {
        // Arrange
        var createHandler = new CreateOrderCommandHandler();
        var command = new CreateOrderCommand
        {
            CustomerName = "Jane Doe",
            Product = "Gadget",
            Quantity = 1,
            Total = 9.99m
        };
        var orderId = await createHandler.Handle(command, CancellationToken.None);

        var queryHandler = new GetOrderByIdQueryHandler();
        var query = new GetOrderByIdQuery { Id = orderId };

        // Act
        var result = await queryHandler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(orderId, result.Id);
        Assert.Equal("Jane Doe", result.CustomerName);
        Assert.Equal("Gadget", result.Product);
    }

    [Fact]
    public async Task Handle_ShouldReturnNull_WhenOrderDoesNotExist()
    {
        // Arrange
        var handler = new GetOrderByIdQueryHandler();
        var query = new GetOrderByIdQuery { Id = Guid.NewGuid() };

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
}
