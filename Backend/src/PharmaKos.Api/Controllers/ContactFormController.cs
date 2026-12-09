using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Contacts;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

/// <summary>Where customers send a message. Reading the messages is for admins, in <see cref="ContactsController"/>.</summary>
[Route("api/contacts")]
[Authorize(Roles = RoleNames.Customer)]
public class ContactFormController(IContactService contacts) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(SaveContactRequest request)
    {
        var contact = await contacts.CreateAsync(request);

        return Created(new { message = "Contact created successfully", contact });
    }
}
