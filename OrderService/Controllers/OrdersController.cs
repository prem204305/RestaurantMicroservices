
namespace OrderService.Controllers;

using Microsoft.AspNetCore.Mvc;
using OrderService.Clients;
using OrderService.Contracts;
using OrderService.Models;

using OrderService.Data;
using OrderService.Messaging;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _context;
    private readonly CustomerApiClient _customerApiClient;
    private readonly OrderEventPublisher _orderEventPublisher;
    private readonly PaymentApiClient _paymentApiClient;
    public OrdersController(OrderDbContext context, CustomerApiClient customerApiClient, PaymentApiClient paymentApiClient, OrderEventPublisher orderEventPublisher)
    {
        _customerApiClient = customerApiClient;
        _paymentApiClient = paymentApiClient;
        _context = context;
        _orderEventPublisher = orderEventPublisher;
    }


    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetOrders()
    {
        var orders = await _context.Orders.ToListAsync();

        return Ok(orders);
    }


    [HttpGet("{id:int}/details")]
    public async Task<IActionResult> GetOrderDetails(int id)
    {
        //var order = Orders.FirstOrDefault(o => o.Id == id);
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
        if (order == null)
        {
            return NotFound("Order Not Found");
        }

        var customer = await _customerApiClient.GetCustomerByIdAsync(order.CustomerId);

        if (customer == null)
        {
            return NotFound("Customer Not found");
        }

        return Ok(new
        {
            OrderId = order.Id,
            order.ProductName,
            order.Quantity,
            order.UnitPrice,
            order.TotalAmount,
            order.Status,
            Customer = customer
        });
    }

    [HttpPost("{id:int}/payments")]
    public async Task<IActionResult> InitiatePayment(int id, [FromBody] InitiateOrderPaymentRequestDto request)
    {
        var order = await _context.Orders
    .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound("Order not found.");
        }

        var paymentRequest = new InitiatePaymentRequestDto
        {
            OrderId = order.Id,
            Amount = order.TotalAmount,
            PaymentMethod = request.PaymentMethod
        };

        var payment = await _paymentApiClient
            .InitiatePaymentAsync(paymentRequest);

        return Ok(payment);
    }

    [HttpPost("{id:int}/publish-event")]
    public async Task<IActionResult> PublishOrderEvent(int id)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound("Order not found.");
        }

        var orderEvent = new OrderCreatedEvent
        {
            EventId = Guid.NewGuid(),
            OrderId = order.Id,
            CustomerId = order.CustomerId,
            ProductName = order.ProductName,
            Quantity = order.Quantity,
            TotalAmount = order.TotalAmount,
            CreatedAt = DateTime.UtcNow
        };

        await _orderEventPublisher.PublishOrderCreatedAsync(orderEvent);

        return Ok(new
        {
            Message = "OrderCreated event published successfully.",
            OrderId = order.Id
        });
    }

}
