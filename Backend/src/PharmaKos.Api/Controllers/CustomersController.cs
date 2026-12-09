using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Customers;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/customers")]
public class CustomersController(ICustomerService customers) : ApiControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterCustomerRequest request)
    {
        var customer = await customers.RegisterAsync(request);

        return Created(new { message = "Customer created successfully", customer });
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> GetAll() => Ok(await customers.GetAllAsync());

    [HttpGet("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> GetById(int id) => Ok(await customers.GetByIdAsync(id));

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Customer}")]
    public async Task<IActionResult> Update(int id, UpdateCustomerRequest request)
    {
        var customer = await customers.UpdateAsync(id, request, CurrentUser);

        return Ok(new { message = "Customer updated successfully", customer });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await customers.DeleteAsync(id);

        return Message("Customer deleted successfully");
    }
}
