using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Domain.Entities;

namespace FiapCloudGames.Application.Mappings;

public static class GameMapping
{
    public static GameResponseDto ToResponse(this Game game) => new(
        game.ExternalId,
        game.Name,
        game.Price,
        game.LaunchAt,
        game.MinAge,
        game.CreatedAt);
}
