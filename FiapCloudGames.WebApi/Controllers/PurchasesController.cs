using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FiapCloudGames.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/purchases")]
public sealed class PurchasesController(IPurchaseService purchaseService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PurchaseResponseDto>> Purchase(
        [FromBody] CreatePurchaseRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await purchaseService.PurchaseAsync(request, cancellationToken);

        if (result.IsFailure)
            throw new FiapCloudGames.Domain.Exceptions.BusinessException(result.Error!.Message);

        return Created($"api/purchases/{result.Value!.ExternalId}", result.Value);
    }

    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyList<PurchaseResponseDto>>> GetMyPurchases(
        CancellationToken cancellationToken)
    {
        var result = await purchaseService.GetMyPurchasesAsync(cancellationToken);

        if (result.IsFailure)
            throw new FiapCloudGames.Domain.Exceptions.BusinessException(result.Error!.Message);

        return Ok(result.Value);
    }
}
