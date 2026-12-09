using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Favorites;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/favorites")]
public class FavoritesController(IFavoriteService favorites) : ApiControllerBase
{
    [HttpPost]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> Add(AddFavoriteRequest request)
    {
        var favorite = await favorites.AddAsync(CurrentUser.UserId, request);

        return Created(new { message = "Favorite added successfully", favorite });
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> GetAll() => Ok(await favorites.GetAllAsync());

    [HttpGet("my-favorites")]
    [Authorize(Roles = RoleNames.Customer)]
    public async Task<IActionResult> GetMine() => Ok(await favorites.GetByUserAsync(CurrentUser.UserId));

    [HttpDelete("my-favorites/{medicineId:int}")]
    [Authorize(Roles = RoleNames.Customer)]
    public Task<IActionResult> DeleteMine(int medicineId) => Delete(CurrentUser.UserId, medicineId);

    [HttpGet("{userId:int}/{medicineId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Get(int userId, int medicineId) =>
        Ok(await favorites.GetAsync(userId, medicineId));

    [HttpDelete("{userId:int}/{medicineId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(int userId, int medicineId)
    {
        await favorites.DeleteAsync(userId, medicineId);

        return Message("Favorite deleted successfully");
    }
}
