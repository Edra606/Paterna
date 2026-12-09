using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Medicines;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/medicines")]
[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Pharmacy},{RoleNames.Pharmacist},{RoleNames.Customer}")]
public class MedicinesController(IMedicineService medicines) : ApiControllerBase
{
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Create(SaveMedicineRequest request)
    {
        var data = await medicines.CreateAsync(request);

        return Created(new { message = "Medicine created successfully", data });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(new { data = await medicines.GetAllAsync() });

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(new { data = await medicines.GetByIdAsync(id) });

    [HttpPut("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Update(int id, SaveMedicineRequest request)
    {
        var data = await medicines.UpdateAsync(id, request);

        return Ok(new { message = "Medicine updated successfully", data });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await medicines.DeleteAsync(id);

        return Message("Medicine deleted successfully");
    }
}
