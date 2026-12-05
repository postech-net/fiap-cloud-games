using FiapCloudGames.Application.DTOs.Auth;

namespace FiapCloudGames.Application.Interfaces;

public interface IJwtTokenService
{
    TokenResponse GenenationToken(long userId, Guid externalId, string name, string email, string role);
}
