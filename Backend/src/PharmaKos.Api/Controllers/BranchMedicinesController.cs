using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.BranchMedicines;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/branch-medicines")]
[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Pharmacy},{RoleNames.Pharmacist},{RoleNames.Customer}")]
public class BranchMedicinesController(IBranchMedicineService branchMedicines) : ApiControllerBase
{
    private const string StaffRoles = $"{RoleNames.Admin},{RoleNames.Pharmacy},{RoleNames.Pharmacist}";

    [HttpPost]
    [Authorize(Roles = StaffRoles)]
    public async Task<IActionResult> Create(SaveBranchMedicineRequest request)
    {
        var data = await branchMedicines.CreateAsync(request, CurrentUser);

        return Created(new { message = "Branch medicine created successfully", data });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await branchMedicines.GetAllAsync(CurrentUser));

    [HttpGet("branch/{branchId:int}")]
    public async Task<IActionResult> GetByBranch(int branchId) =>
        Ok(await branchMedicines.GetByBranchAsync(branchId, CurrentUser));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await branchMedicines.GetByIdAsync(id, CurrentUser));

    [HttpPut("{id:int}")]
    [Authorize(Roles = StaffRoles)]
    public async Task<IActionResult> Update(int id, SaveBranchMedicineRequest request)
    {
        var data = await branchMedicines.UpdateAsync(id, request, CurrentUser);

        return Ok(new { message = "Branch medicine updated successfully", data });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = StaffRoles)]
    public async Task<IActionResult> Delete(int id)
    {
        await branchMedicines.DeleteAsync(id, CurrentUser);

        return Message("Branch medicine deleted successfully");
    }
}
