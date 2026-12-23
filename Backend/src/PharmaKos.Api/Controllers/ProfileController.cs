using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Profiles;
using PharmaKos.Application.Users;

namespace PharmaKos.Api.Controllers;

/// <summary>The signed-in user's own account. Separate from <see cref="UsersController"/>, which is for admins only.</summary>
[Route("api/users/profile")]
[Authorize]
public class ProfileController(IProfileService profiles) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await profiles.GetAsync(CurrentUser));

    [HttpPut]
    public async Task<IActionResult> Update(UpdateUserRequest request)
    {
        var user = await profiles.UpdateAsync(request, CurrentUser);

        return Ok(new { message = "Profile updated successfully", user });
    }
}
