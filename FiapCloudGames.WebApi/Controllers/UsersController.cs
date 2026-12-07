using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Domain.Enums;
using FiapCloudGames.WebApi.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FiapCloudGames.WebApi.Controllers;

[Authorize(Roles = nameof(UserRoles.User))]
[ApiController]
[Route("api/users")]
public sealed class UsersController(IUserService userService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> Create(
        CreateUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await userService.CreateAsync(request, cancellationToken);
        if (result.IsSuccess)
            return Ok(result.Value);

        return ResultActionResult.ToFailure(this, result);
    }

    [HttpPut("{externalId:guid}")]
    public async Task<ActionResult<UserResponseDto>> Update(
        Guid externalId,
        UpdateUserRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await userService.UpdateAsync(externalId, request, cancellationToken);
        if (result.IsSuccess)
            return Ok(result.Value);

        return ResultActionResult.ToFailure(this, result);
    }

    [HttpGet("{externalId:guid}")]
    public async Task<ActionResult<UserResponseDto>> GetById(Guid externalId,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetByIdAsync(externalId, cancellationToken);
        if (result.IsSuccess)
            return Ok(result.Value);

        return ResultActionResult.ToFailure(this, result);
    }
}
