using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FiapCloudGames.WebApi.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController(IUserService userService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> Create(
        UserRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await userService.CreateAsync(request, cancellationToken);
        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error!.Code switch
        {
            "duplicate_email" => Conflict(new { message = result.Error.Message }),
            _ => BadRequest(new { message = result.Error.Message })
        };
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserResponseDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await userService.GetAllAsync(cancellationToken);
        return Ok(result.Value);
    }
}
