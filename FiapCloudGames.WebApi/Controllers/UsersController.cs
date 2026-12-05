using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FiapCloudGames.WebApi.Controllers;

[Authorize(Roles = "User")]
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

    [HttpPut("{externalId:guid}")]
    public async Task<ActionResult<UserResponseDto>> Update(
        Guid externalId,
        UserUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await userService.UpdateAsync(externalId, request, cancellationToken);
        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error!.Code switch
        {
            "not_found" => NotFound(new { message = result.Error.Message }),
            _ => BadRequest(new { message = result.Error.Message })
        };
    }

    [HttpGet("{externalId:guid}")]
    public async Task<ActionResult<UserResponseDto>> GetById(Guid externalId,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetByIdAsync(externalId, cancellationToken);
        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error!.Code == "not_found"
            ? NotFound(new { message = result.Error.Message })
            : BadRequest(new { message = result.Error.Message });
    }
}
