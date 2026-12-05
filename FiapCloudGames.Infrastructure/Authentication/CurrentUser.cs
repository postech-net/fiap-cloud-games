using FiapCloudGames.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace FiapCloudGames.Infrastructure.Authentication;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public bool IsAuthenticated =>
        httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;

    public long? UserId
    {
        get
        {
            var value = httpContextAccessor.HttpContext?
                .User
                .FindFirstValue("user_id");

            return long.TryParse(value, out var userId) ? userId : null;
        }
    }
}
