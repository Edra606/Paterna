using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.WorkSchedules;

namespace PharmaKos.Api.Controllers;

[Route("api/work-schedules")]
[Authorize]
public class WorkSchedulesController(IWorkScheduleService schedules) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(SaveWorkScheduleRequest request)
    {
        var schedule = await schedules.CreateAsync(request, CurrentUser);

        return Created(new { message = "Work schedule created successfully", schedule });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await schedules.GetAllAsync(CurrentUser));

    [HttpGet("branch/{branchId:int}")]
    public async Task<IActionResult> GetByBranch(int branchId) =>
        Ok(await schedules.GetByBranchAsync(branchId, CurrentUser));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await schedules.GetByIdAsync(id, CurrentUser));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveWorkScheduleRequest request)
    {
        var schedule = await schedules.UpdateAsync(id, request, CurrentUser);

        return Ok(new { message = "Work schedule updated successfully", schedule });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await schedules.DeleteAsync(id, CurrentUser);

        return Message("Work schedule deleted successfully");
    }
}
