namespace FiapCloudGames.Application.DTOs;

public sealed record UserRequestDto(
    string Name,
    string Email,
    string Password,
    DateOnly BirthDate);
