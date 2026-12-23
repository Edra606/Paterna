using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using PharmaKos.Api.Contracts;
using PharmaKos.Application.Common;
using PharmaKos.Infrastructure.Security;

namespace PharmaKos.Api.Controllers;

/// <summary>What every controller shares: the signed-in user and the response formats.</summary>
[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>The signed-in user. Only use it in actions that require authorization.</summary>
    protected CurrentUser CurrentUser => new(
        int.Parse(User.FindFirst(JwtTokenService.UserIdClaim)!.Value, CultureInfo.InvariantCulture),
        User.FindAll(JwtTokenService.RolesClaim).Select(claim => claim.Value).ToList());

    protected ObjectResult Created(object body) => StatusCode(StatusCodes.Status201Created, body);

    protected OkObjectResult Message(string message) => Ok(new MessageResponse(message));
}
