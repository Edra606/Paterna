using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Reminders;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/reminders")]
public class RemindersController(IReminderService reminders) : ApiControllerBase
{
    [HttpPost]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> Create(SaveReminderRequest request)
    {
        var reminder = await reminders.CreateAsync(request, CurrentUser.UserId);

        return Created(new { message = "Reminder created successfully", reminder });
    }

    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Customer}")]
    public async Task<IActionResult> GetAll() => Ok(await reminders.GetAllAsync());

    [HttpGet("my-reminders")]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> GetMine() => Ok(await reminders.GetMineAsync(CurrentUser.UserId));

    [HttpGet("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> GetById(int id) => Ok(await reminders.GetByIdAsync(id));

    [HttpPut("{id:int}")]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> Update(int id, SaveReminderRequest request)
    {
        var reminder = await reminders.UpdateAsync(id, request, CurrentUser.UserId);

        return Ok(new { message = "Reminder updated successfully", reminder });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> Delete(int id)
    {
        await reminders.DeleteAsync(id, CurrentUser.UserId);

        return Message("Reminder deleted successfully");
    }
}
