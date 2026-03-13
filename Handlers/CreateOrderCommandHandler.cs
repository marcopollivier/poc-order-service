using OrderService.Infrastructure;
using OrderService.Commands;
using OrderService.Models;

namespace OrderService.Handlers;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    public static readonly List<Order> Orders = new();

    public Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerName = request.CustomerName,
            Product = request.Product,
            Quantity = request.Quantity,
            Total = request.Total,
            CreatedAt = DateTime.UtcNow
        };

        Orders.Add(order);

        return Task.FromResult(order.Id);
    }
}
