namespace FiapCloudGames.Application.DTOs;

public record GameResponseDto(
long Id,
string Name,
decimal Price,
DateTimeOffset LaunchAt,
int MinAge,
DateTimeOffset CreatedAt);
