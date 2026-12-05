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

    [HttpGet("{id:long}")]
    [Authorize]
    public async Task<IActionResult> GerUserByExternalId([FromRoute] long id, CancellationToken cancellationToken)
    {
        var games = await gameService.GetByIdAsync(id, cancellationToken);
        return Ok(games);
    }

    [HttpPost()]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task<IActionResult> CreateGame([FromBody] CreateGameRequestDTO request, CancellationToken cancellationToken)
    {
        var games = await gameService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GerUserByExternalId), new { id = games.Value!.Id }, games);
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = nameof(UserRoles.Admin))]
    public async Task<IActionResult> UpdateGame([FromRoute] long id, [FromBody] UpdateGameRequestDTO request, CancellationToken cancellationToken)
    {
        var game = await gameService.UpdateAsync(id, request, cancellationToken);
        return Ok(game.Value);
    }
}
