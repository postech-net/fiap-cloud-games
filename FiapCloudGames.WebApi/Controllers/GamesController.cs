using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FiapCloudGames.WebApi.Results;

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
    public async Task<ActionResult<GameResponseDto>> GerUserByExternalId([FromRoute] Guid uuid, CancellationToken cancellationToken)
    {
        var games = await gameService.GetByIdAsync(uuid, cancellationToken);
        if (games.IsFailure)
            return ResultActionResult.ToFailure(this, games);

        return Ok(games.Value);
    }

    [HttpPost()]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task<ActionResult<GameResponseDto>> CreateGame([FromBody] CreateGameRequestDto request, CancellationToken cancellationToken)
    {
        var games = await gameService.CreateAsync(request, cancellationToken);
        if (games.IsFailure)
            return ResultActionResult.ToFailure(this, games);

        return Created(nameof(games.Value), games);
    }

    [HttpPut("{uuid:Guid}")]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task<ActionResult<GameResponseDto>> UpdateGame([FromRoute] Guid uuid, [FromBody] UpdateGameRequestDto request, CancellationToken cancellationToken)
    {
        var game = await gameService.UpdateAsync(uuid, request, cancellationToken);
        if (game.IsFailure)
            return ResultActionResult.ToFailure(this, game);

        return Ok(game.Value);
    }
}
