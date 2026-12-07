namespace FiapCloudGames.Application.DTOs;

public sealed record CreateUserRequestDto(
    string Name,
    string Email,
    string Password,
    DateOnly BirthDate);
