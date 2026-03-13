using Microsoft.AspNetCore.Mvc;
using OrderService.Commands;
using OrderService.Infrastructure;
using OrderService.Models;
using OrderService.Queries;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IDispatcher _dispatcher;

    public OrdersController(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create(CreateOrderCommand command)
    {
        var id = await _dispatcher.Send(command);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Order>> GetById(Guid id)
    {
        var order = await _dispatcher.Send(new GetOrderByIdQuery { Id = id });
        if (order is null)
            return NotFound();
        return Ok(order);
    }

    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetAll()
    {
        var orders = await _dispatcher.Send(new GetAllOrdersQuery());
        return Ok(orders);
    }
}
