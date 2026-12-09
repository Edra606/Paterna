using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Branches;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/branches")]
[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Pharmacy},{RoleNames.Pharmacist},{RoleNames.Customer}")]
public class BranchesController(IBranchService branches) : ApiControllerBase
{
    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Pharmacy}")]
    public async Task<IActionResult> Create(SaveBranchRequest request)
    {
        var data = await branches.CreateAsync(request, CurrentUser);

        return Created(new { message = "Branch created successfully", data });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(new { data = await branches.GetAllAsync(CurrentUser) });

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) =>
        Ok(new { data = await branches.GetByIdAsync(id, CurrentUser) });

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Pharmacy}")]
    public async Task<IActionResult> Update(int id, SaveBranchRequest request)
    {
        var data = await branches.UpdateAsync(id, request, CurrentUser);

        return Ok(new { message = "Branch updated successfully", data });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await branches.DeleteAsync(id);

        return Message("Branch deleted successfully");
    }
}
