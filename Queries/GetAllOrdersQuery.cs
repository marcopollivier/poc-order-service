using MediatR;
using OrderService.Models;

namespace OrderService.Queries;

public class GetAllOrdersQuery : IRequest<List<Order>>
{
}
