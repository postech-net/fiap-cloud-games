namespace FiapCloudGames.Application.DTOs;

public record UpdateGameRequestDTO(
    string Name,
    decimal Price,
    DateTime LaunchAt,
    int MinAge);
