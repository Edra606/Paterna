using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Reports;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/reports")]
public class ReportsController(IReportService reports) : ApiControllerBase
{
    [HttpPost]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> Create(SaveReportRequest request)
    {
        var report = await reports.CreateAsync(request, CurrentUser.UserId);

        return Created(new { message = "Report created successfully", report });
    }

    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Customer}")]
    public async Task<IActionResult> GetAll() => Ok(await reports.GetAllAsync());

    [HttpGet("my-reports")]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> GetMine() => Ok(await reports.GetMineAsync(CurrentUser.UserId));

    [HttpGet("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> GetById(int id) => Ok(await reports.GetByIdAsync(id));

    [HttpPut("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Update(int id, SaveReportRequest request)
    {
        var report = await reports.UpdateAsync(id, request);

        return Ok(new { message = "Report updated successfully", report });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await reports.DeleteAsync(id);

        return Message("Report deleted successfully");
    }
}
