using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.DTOs.Auth;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Mappings;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Entities;
using FluentValidation;

namespace FiapCloudGames.Application.Services;

public sealed class UserService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IValidator<UserRequestDto> validator,
    IValidator<UserUpdateRequest> updateValidator) : IUserService
{
    public async Task<Result<UserResponseDto>> CreateAsync(
        UserRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validatorResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validatorResult.IsValid)
        {
            var errors = validatorResult.Errors
             .Select(e => e.ErrorMessage)
             .ToList();

            return Result<UserResponseDto>.Failure(
                "validation_error",
                string.Join(", ", errors));
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await userRepository.GetByEmailAsync(email, cancellationToken) is not null)
            return Result<UserResponseDto>.Failure("duplicate_email", "Já existe um usuário com este e-mail.");

        try
        {
            var user = User.Create(
                request.Name,
                email,
                passwordHasher.Hash(request.Password),
                request.BirthDate);

            await userRepository.AddAsync(user, cancellationToken);
            await userRepository.SaveChangesAsync(cancellationToken);
            return Result<UserResponseDto>.Success(user.ToResponse());
        }
        catch (ArgumentException exception)
        {
            return Result<UserResponseDto>.Failure("validation_error", exception.Message);
        }
    }

    public async Task<Result<UserResponseDto>> UpdateAsync(
        Guid externalId,
        UserUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        var validatorResult = await updateValidator.ValidateAsync(request, cancellationToken);

        if (!validatorResult.IsValid)
        {
            var errors = validatorResult.Errors.Select(error => error.ErrorMessage);
            return Result<UserResponseDto>.Failure("validation_error", string.Join(", ", errors));
        }

        var user = await userRepository.GetByExternalIdAsync(externalId, cancellationToken);
        if (user is null)
            return Result<UserResponseDto>.Failure("not_found", "Usuário não encontrado.");

        try
        {
            user.Update(request.Name, passwordHasher.Hash(request.Password));
        }
        catch (ArgumentException exception)
        {
            return Result<UserResponseDto>.Failure("validation_error", exception.Message);
        }

        await userRepository.SaveChangesAsync(cancellationToken);
        return Result<UserResponseDto>.Success(user.ToResponse());
    }

    public async Task<Result<IReadOnlyList<UserResponseDto>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        return Result<IReadOnlyList<UserResponseDto>>.Success(
            users.Select(user => user.ToResponse()).ToList());
    }

    public async Task<Result<UserResponseDto>> GetByIdAsync(
        Guid externalId,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByExternalIdAsync(externalId, cancellationToken);
        return user is null
            ? Result<UserResponseDto>.Failure("not_found", "Usuário não encontrado.")
            : Result<UserResponseDto>.Success(user.ToResponse());
    }

    public async Task<Result<TokenResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Result<TokenResponse>.Failure("invalid_credentials", "E-mail ou senha inválidos.");

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null || user.IsBlocked || !passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result<TokenResponse>.Failure("invalid_credentials", "E-mail ou senha inválidos.");

        return Result<TokenResponse>.Success(jwtTokenService.GenenationToken(
            user.Id,
            user.ExternalId,
            user.Name,
            user.Email.Value,
            user.Role.ToString()));
    }
}
