using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Domain.Entities;

namespace FiapCloudGames.Application.Mappings;

public static class UserMapping
{
    public static UserResponseDto ToResponse(this User user) => new(
        user.Id,
        user.Name,
        user.Email,
        user.BirthDate,
        user.IsBlocked,
        user.Role,
        user.CreatedAt);
}
