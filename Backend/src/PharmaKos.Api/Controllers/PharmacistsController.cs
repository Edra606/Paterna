using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Pharmacists;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/pharmacists")]
[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Pharmacy}")]
public class PharmacistsController(IPharmacistService pharmacists) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreatePharmacistRequest request)
    {
        var data = await pharmacists.CreateAsync(request, CurrentUser);

        return Created(new { message = "Pharmacist created successfully", data });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(new { data = await pharmacists.GetAllAsync(CurrentUser) });

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(new { data = await pharmacists.GetByIdAsync(id, CurrentUser) });

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdatePharmacistRequest request)
    {
        var data = await pharmacists.UpdateAsync(id, request, CurrentUser);

        return Ok(new { message = "Pharmacist updated successfully", data });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await pharmacists.DeleteAsync(id);

        return Message("Pharmacist deleted successfully");
    }
}
