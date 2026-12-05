using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FiapCloudGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController(IGameService gameService) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll(
    CancellationToken cancellationToken)
    {
        var games = await gameService.GetAllAsync(cancellationToken);
        return Ok(games);
    }

    [HttpGet("{uuid:guid}")]
    [Authorize]
    public async Task<IActionResult> GerUserByExternalId([FromRoute] Guid uuid, CancellationToken cancellationToken)
    {
        var games = await gameService.GetByIdAsync(uuid, cancellationToken);
        return Ok(games.Value);
    }

    [HttpPost()]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task<IActionResult> CreateGame([FromBody] CreateGameRequestDTO request, CancellationToken cancellationToken)
    {
        var games = await gameService.CreateAsync(request, cancellationToken);
        return Created(nameof(games.Value), games);
    }

    [HttpPut("{uuid:Guid}")]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task<IActionResult> UpdateGame([FromRoute] Guid uuid, [FromBody] UpdateGameRequestDTO request, CancellationToken cancellationToken)
    {
        var game = await gameService.UpdateAsync(uuid, request, cancellationToken);
        return Ok(game.Value);
    }
}
