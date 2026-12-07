namespace FiapCloudGames.Application.DTOs;

public sealed record UpdateGameRequestDto(
    string Name,
    decimal Price,
    DateTime LaunchAt,
    int MinAge);
