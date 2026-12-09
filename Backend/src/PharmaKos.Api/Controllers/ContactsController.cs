using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Contacts;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/contacts")]
[Authorize(Roles = RoleNames.Admin)]
public class ContactsController(IContactService contacts) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await contacts.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await contacts.GetByIdAsync(id));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveContactRequest request)
    {
        var contact = await contacts.UpdateAsync(id, request);

        return Ok(new { message = "Contact updated successfully", contact });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await contacts.DeleteAsync(id);

        return Message("Contact deleted successfully");
    }
}
