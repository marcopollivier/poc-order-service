using OrderService.Infrastructure;
using OrderService.Models;
using OrderService.Queries;

namespace OrderService.Handlers;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, List<Order>>
{
    public Task<List<Order>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(CreateOrderCommandHandler.Orders.ToList());
    }
}
