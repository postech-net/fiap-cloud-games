namespace FiapCloudGames.Application.DTOs;

public record CreateGameRequestDTO(string Name, decimal Price, DateTime LaunchAt, int MinAge)
{
}
