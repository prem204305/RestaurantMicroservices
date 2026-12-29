namespace CustomerService.Controllers;

using CustomerService.Models;
using Microsoft.AspNetCore.Mvc;
using CustomerService.Data;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]

public class CustomersController : ControllerBase
{
    private readonly CustomerDbContext _context;

    public CustomersController(CustomerDbContext context)
    {
        _context = context;
    }


    [HttpGet]
    public async Task<ActionResult<List<Customer>>> GetCustomers()
    {
        var customers = await _context.Customers.ToListAsync();

        return Ok(customers);
    }


    [HttpGet("{id:int}")]
    public async Task<ActionResult<Customer>> GetCustomerById(int id)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer == null)
        {
            return NotFound();
        }

        return Ok(customer);
    }

}
