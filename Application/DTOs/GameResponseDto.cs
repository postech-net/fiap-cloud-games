namespace FiapCloudGames.Application.DTOs;

public record GameResponseDto(
Guid ExternalId,
string Name,
decimal Price,
DateTimeOffset LaunchAt,
int MinAge,
DateTimeOffset CreatedAt);
