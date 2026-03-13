using MediatR;
using OrderService.Models;

namespace OrderService.Queries;

public class GetOrderByIdQuery : IRequest<Order?>
{
    public Guid Id { get; set; }
}
