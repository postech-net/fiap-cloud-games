namespace FiapCloudGames.Application.DTOs;

public sealed record CreateGameRequestDto(
    string Name,
    decimal Price,
    DateTime LaunchAt,
    int MinAge);
