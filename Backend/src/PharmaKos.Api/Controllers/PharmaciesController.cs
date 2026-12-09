using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Application.Pharmacies;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Api.Controllers;

[Route("api/pharmacies")]
public class PharmaciesController(IPharmacyService pharmacies) : ApiControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterPharmacyRequest request)
    {
        var data = await pharmacies.RegisterAsync(request);

        return Created(new { message = "Pharmacy registered successfully", data });
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Create(RegisterPharmacyRequest request)
    {
        var data = await pharmacies.RegisterAsync(request);

        return Created(new { message = "Pharmacy created successfully", data });
    }

    [HttpGet]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Customer},{RoleNames.Pharmacy}")]
    public async Task<IActionResult> GetAll() => Ok(new { data = await pharmacies.GetAllAsync() });

    [HttpGet("{licenseId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Pharmacy}")]
    public async Task<IActionResult> GetById(int licenseId) =>
        Ok(new { data = await pharmacies.GetByIdAsync(licenseId) });

    [HttpPut("{licenseId:int}")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Pharmacy}")]
    public async Task<IActionResult> Update(int licenseId, UpdatePharmacyRequest request)
    {
        var data = await pharmacies.UpdateAsync(licenseId, request, CurrentUser);

        return Ok(new { message = "Pharmacy updated successfully", data });
    }

    [HttpDelete("{licenseId:int}")]
    [Authorize(Roles = RoleNames.Admin)]
    public async Task<IActionResult> Delete(int licenseId)
    {
        await pharmacies.DeleteAsync(licenseId);

        return Message("Pharmacy deleted successfully");
    }
}
