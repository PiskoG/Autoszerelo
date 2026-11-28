using Autoszerelo.Api.Mappers;
using Autoszerelo.Api.Services;
using Autoszerelo.Contracts.Customers;
using Microsoft.AspNetCore.Mvc;

namespace Autoszerelo.Api.Controllers;


[ApiController]
[Route("[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }


    [HttpGet]
    public async Task<ActionResult<GetCustomersResponse>> GetCustomers()
    {
        var customers = await _customerService.GetCustomersAsync();
        return Ok(new GetCustomersResponse { Customers = customers.ToDto() });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> GetCustomer(int id)
    {
        var customer = await _customerService.GetCustomerAsync(id);
        return Ok(customer.toDto());
    }

    [HttpPost]
    public async Task<ActionResult<AddCustomerResponse>> AddCustomer( CustomerRequest request)
    {
        await _customerService.AddCustomerAsync(request.ToEntity());
        return NoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> UpdateCustomer(int id, CustomerRequest request)
    {
        await _customerService.UpdateCustomerAsync(id, request.ToEntity());
        return NoContent();
    }
    
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteCustomer(int id)
    {await  _customerService.DeleteCustomerAsync(id);
        return NoContent();
    }
    
    
}