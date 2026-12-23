using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Api.Contracts;
using PharmaKos.Application.Users;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/users")]
[Authorize(Roles = RoleNames.Admin)]
public class UsersController(IUserService users) : ApiControllerBase
{
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterUserRequest request)
    {
        var user = await users.RegisterAsync(request);

        return Created(new { message = "Account created successfully", user });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await users.LoginAsync(request);

        return Ok(new LoginResponse("Login successful", result.AccessToken, result.RefreshToken, result.User));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request) =>
        Ok(new RefreshTokenResponse(await users.RefreshAsync(request.RefreshToken)));

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await users.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await users.GetByIdAsync(id));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUserRequest request)
    {
        var user = await users.UpdateAsync(id, request);

        return Ok(new { message = "User updated successfully", user });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await users.DeleteAsync(id);

        return Message("User deleted successfully");
    }
}
