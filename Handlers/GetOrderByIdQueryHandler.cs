using OrderService.Infrastructure;
using OrderService.Models;
using OrderService.Queries;

namespace OrderService.Handlers;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, Order?>
{
    public Task<Order?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = CreateOrderCommandHandler.Orders.FirstOrDefault(o => o.Id == request.Id);
        return Task.FromResult(order);
    }
}
