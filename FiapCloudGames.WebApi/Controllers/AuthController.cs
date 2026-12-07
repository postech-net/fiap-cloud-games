using FiapCloudGames.Application.DTOs.Auth;
using FiapCloudGames.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FiapCloudGames.WebApi.Results;

namespace FiapCloudGames.WebApi.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IUserService userService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(
        LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await userService.LoginAsync(request, cancellationToken);
        if (result.IsFailure)
            return ResultActionResult.ToFailure(this, result);

        return Ok(result.Value);
    }
}
