using FiapCloudGames.Application.DTOs.Auth;

namespace FiapCloudGames.Application.Interfaces;

public interface ITokenService
{
    TokenResponse GenenationToken(Guid userId, string name, string email, string rule);
}
