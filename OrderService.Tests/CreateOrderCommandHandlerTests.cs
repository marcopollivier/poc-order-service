using OrderService.Commands;
using OrderService.Handlers;
using OrderService.Models;

namespace OrderService.Tests;

public class CreateOrderCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnGuid_AndStoreOrder()
    {
        // Arrange
        var handler = new CreateOrderCommandHandler();
        var command = new CreateOrderCommand
        {
            CustomerName = "John Doe",
            Product = "Widget",
            Quantity = 3,
            Total = 29.99m
        };
        var initialCount = CreateOrderCommandHandler.Orders.Count;

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotEqual(Guid.Empty, result);
        Assert.True(CreateOrderCommandHandler.Orders.Count > initialCount);

        var storedOrder = CreateOrderCommandHandler.Orders.First(o => o.Id == result);
        Assert.Equal(result, storedOrder.Id);
        Assert.Equal("John Doe", storedOrder.CustomerName);
        Assert.Equal("Widget", storedOrder.Product);
        Assert.Equal(3, storedOrder.Quantity);
        Assert.Equal(29.99m, storedOrder.Total);
    }
}
