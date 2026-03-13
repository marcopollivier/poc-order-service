using OrderService.Commands;
using OrderService.Handlers;
using OrderService.Infrastructure;
using OrderService.Models;
using OrderService.Queries;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IDispatcher, Dispatcher>();
builder.Services.AddScoped<IRequestHandler<CreateOrderCommand, Guid>, CreateOrderCommandHandler>();
builder.Services.AddScoped<IRequestHandler<GetOrderByIdQuery, Order?>, GetOrderByIdQueryHandler>();
builder.Services.AddScoped<IRequestHandler<GetAllOrdersQuery, List<Order>>, GetAllOrdersQueryHandler>();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
