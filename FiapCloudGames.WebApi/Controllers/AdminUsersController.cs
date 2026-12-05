using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FiapCloudGames.WebApi.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/admin/users")]
public sealed class AdminUsersController(IAdminUserService adminUserService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserResponseDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await adminUserService.GetAllUsersAsync(cancellationToken);
        return Ok(result.Value);
    }

    [HttpGet("{externalId:guid}")]
    public async Task<ActionResult<UserResponseDto>> GetById(
        Guid externalId,
        CancellationToken cancellationToken)
    {
        var result = await adminUserService.GetByIdAsync(externalId, cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost("{externalId:guid}/block")]
    public async Task<ActionResult<UserResponseDto>> Block(
        Guid externalId,
        CancellationToken cancellationToken)
    {
        var result = await adminUserService.BlockAsync(externalId, cancellationToken);
        return ToActionResult(result);
    }

    [HttpPost("{externalId:guid}/unblock")]
    public async Task<ActionResult<UserResponseDto>> Unblock(
        Guid externalId,
        CancellationToken cancellationToken)
    {
        var result = await adminUserService.UnblockAsync(externalId, cancellationToken);
        return ToActionResult(result);
    }

    [HttpPut("{externalId:guid}/role")]
    public async Task<ActionResult<UserResponseDto>> ChangeRole(
        Guid externalId,
        ChangeUserRoleRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(request.Role))
            return BadRequest(new { message = "Role inválida." });

        var result = await adminUserService.ChangeRoleAsync(externalId, request.Role, cancellationToken);
        return ToActionResult(result);
    }

    private ActionResult<UserResponseDto> ToActionResult(
        Result<UserResponseDto> result)
    {
        if (result.IsSuccess)
            return Ok(result.Value);

        return result.Error!.Code == "not_found"
            ? NotFound(new { message = result.Error.Message })
            : BadRequest(new { message = result.Error.Message });
    }
}