using FiapCloudGames.Domain.Enums;

namespace FiapCloudGames.Application.DTOs;

public sealed record ChangeUserRoleRequest(UserRoles Role);
