using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FiapCloudGames.WebApi.Results;

namespace FiapCloudGames.WebApi.Controllers;

[ApiController]
[Route("api/promotions")]
public sealed class PromotionsController(IPromotionService promotionService) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<PromotionResponseDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await promotionService.GetAllAsync(cancellationToken);
        if (result.IsFailure)
            return ResultActionResult.ToFailure(this, result);

        return Ok(result.Value);

    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<PromotionResponseDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await promotionService.GetByIdAsync(id, cancellationToken);
        if (result.IsFailure)
            return ResultActionResult.ToFailure(this, result);

        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task<ActionResult<PromotionResponseDto>> Create(
        [FromBody] CreatePromotionRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await promotionService.CreateAsync(request, cancellationToken);
        if (result.IsFailure)
            return ResultActionResult.ToFailure(this, result);

        return Created($"api/promotions/{result.Value!.ExternalId}", result.Value);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task<ActionResult<PromotionResponseDto>> Update(
        Guid id,
        [FromBody] UpdatePromotionRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await promotionService.UpdateAsync(id, request, cancellationToken);
        if (result.IsFailure)
            return ResultActionResult.ToFailure(this, result);

        return Ok(result.Value);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await promotionService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
