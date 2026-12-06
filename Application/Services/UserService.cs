using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.DTOs.Auth;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Mappings;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Domain.Exceptions;
using FiapCloudGames.Infrastructure.Data.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace FiapCloudGames.Application.Services;

public sealed class UserService(
    IUserRepository userRepository,
    IDbRepository dbRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IValidator<UserRequestDto> validator,
    IValidator<UserUpdateRequest> updateValidator,
    ILogger<UserService> logger) : IUserService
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

            logger.LogWarning("Falha na criação de usuário por erro de validação: {Errors}", string.Join(", ", errors));

            return Result<UserResponseDto>.Failure(
                "validation_error",
                string.Join(", ", errors));
        }

        var email = request.Email.Trim().ToLowerInvariant();
        if (await userRepository.GetByEmailAsync(email, cancellationToken) is not null)
        {
            logger.LogWarning("Falha na criação de usuário: e-mail já cadastrado.");
            return Result<UserResponseDto>.Failure("duplicate_email", "Já existe um usuário com este e-mail.");
        }

        try
        {
            var user = User.Create(
                request.Name,
                email,
                passwordHasher.Hash(request.Password),
                request.BirthDate);

            await userRepository.AddAsync(user, cancellationToken);
            await dbRepository.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Usuário criado com sucesso: {UserId}", user.ExternalId);
            return Result<UserResponseDto>.Success(user.ToResponse());
        }
        catch (ArgumentException exception)
        {
            logger.LogWarning(exception, "Falha na criação de usuário por erro de domínio.");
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
            logger.LogWarning("Falha na atualização de usuário por erro de validação: {Errors}", string.Join(", ", errors));
            return Result<UserResponseDto>.Failure("validation_error", string.Join(", ", errors));
        }

        var user = await userRepository.GetByExternalIdAsync(externalId, cancellationToken);
        if (user is null)
        {
            logger.LogWarning("Falha na atualização de usuário: usuário não encontrado. {UserId}", externalId);
            throw new NotFoundException(nameof(User));
        }

        try
        {
            user.Update(request.Name, passwordHasher.Hash(request.Password));
        }
        catch (ArgumentException exception)
        {
            logger.LogWarning(exception, "Falha na atualização de usuário por erro de domínio. {UserId}", externalId);
            return Result<UserResponseDto>.Failure("validation_error", exception.Message);
        }

        await dbRepository.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Usuário atualizado com sucesso: {UserId}", externalId);
        return Result<UserResponseDto>.Success(user.ToResponse());
    }

    public async Task<Result<IReadOnlyList<UserResponseDto>>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var users = await userRepository.GetAllAsync(cancellationToken);
        logger.LogInformation("Usuários consultados com sucesso. Quantidade: {Count}", users.Count);
        return Result<IReadOnlyList<UserResponseDto>>.Success(
            users.Select(user => user.ToResponse()).ToList());
    }

    public async Task<Result<UserResponseDto>> GetByIdAsync(
        Guid externalId,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByExternalIdAsync(externalId, cancellationToken);
        if (user is null)
        {
            logger.LogWarning("Falha na consulta de usuário: usuário não encontrado. {UserId}", externalId);
            throw new NotFoundException(nameof(User));
        }

        return Result<UserResponseDto>.Success(user.ToResponse());
    }

    public async Task<Result<TokenResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            logger.LogWarning("Falha de login: credenciais não informadas.");
            return Result<TokenResponse>.Failure("invalid_credentials", "E-mail ou senha inválidos.");
        }

        var email = request.Email.Trim().ToLowerInvariant();
        var user = await userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null || user.IsBlocked || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            logger.LogWarning("Falha de login para o e-mail informado.");
            return Result<TokenResponse>.Failure("invalid_credentials", "E-mail ou senha inválidos.");
        }

        logger.LogInformation("Login realizado com sucesso: {UserId}", user.ExternalId);
        return Result<TokenResponse>.Success(jwtTokenService.GenenationToken(
            user.Id,
            user.ExternalId,
            user.Name,
            user.Email.Value,
            user.Role.ToString()));
    }
}
