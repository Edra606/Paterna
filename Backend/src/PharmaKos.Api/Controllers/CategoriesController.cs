using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Categories;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/categories")]
[Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Pharmacy},{RoleNames.Pharmacist},{RoleNames.Customer}")]
public class CategoriesController(ICategoryService categories) : ApiControllerBase
{
    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Create(SaveCategoryRequest request)
    {
        var data = await categories.CreateAsync(request);

        return Created(new { message = "Category created successfully", data });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(new { data = await categories.GetAllAsync() });

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(new { data = await categories.GetByIdAsync(id) });

    [HttpPut("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Update(int id, SaveCategoryRequest request)
    {
        var data = await categories.UpdateAsync(id, request);

        return Ok(new { message = "Category updated successfully", data });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await categories.DeleteAsync(id);

        return Message("Category deleted successfully");
    }
}
