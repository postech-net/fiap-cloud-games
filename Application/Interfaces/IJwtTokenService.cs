using FiapCloudGames.Application.DTOs.Auth;

namespace FiapCloudGames.Application.Interfaces;

public interface IJwtTokenService
{
    TokenResponse GenenationToken(Guid userId, string name, string email, string role);
}
