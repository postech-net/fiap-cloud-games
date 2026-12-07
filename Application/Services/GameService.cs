using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Mappings;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Domain.Exceptions;
using FluentValidation;
using Microsoft.Extensions.Logging;
using DomainValidationException = FiapCloudGames.Domain.Exceptions.ValidationException;

namespace FiapCloudGames.Application.Services;

public class GameService(
    IGameRepository gameRepository,
    IDbRepository dbRository,
    IValidator<CreateGameRequestDto> createValidator,
    IValidator<UpdateGameRequestDto> updateValidator,
    ILogger<GameService> logger) : IGameService
{
    public Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken = default) =>
        gameRepository.GetAllAsync(cancellationToken);

    public async Task<Result<GameResponseDto>> GetByIdAsync(Guid externalId, CancellationToken cancellationToken = default)
    {
        var game = await gameRepository.GetByIdAsync(externalId, cancellationToken);

        return game is null
            ? throw new NotFoundException(nameof(Game)) : Result<GameResponseDto>.Success(game.ToResponse());
    }

    public async Task<Result<GameResponseDto>> CreateAsync(CreateGameRequestDto request, CancellationToken cancellationToken = default)
    {
        var validatorResult = await createValidator.ValidateAsync(request, cancellationToken);

        if (!validatorResult.IsValid)
        {
            var errors = validatorResult.Errors.Select(error => error.ErrorMessage);
            return Result<GameResponseDto>.Failure("validation_error", string.Join(", ", errors));
        }

        try
        {
            var game = Game.Create(request.Name, request.Price, request.LaunchAt, request.MinAge);
            await gameRepository.AddAsync(game, cancellationToken);
            await dbRository.SaveChangesAsync(cancellationToken);
            return Result<GameResponseDto>.Success(game.ToResponse());
        }
        catch (ArgumentException ex)
        {
            logger.LogError(ex, "Erro ao criar o game: {GameName}", request.Name);
            throw new DomainValidationException(ex.Message);
        }
    }

    public async Task<Result<GameResponseDto>> UpdateAsync(Guid externalId, UpdateGameRequestDto request, CancellationToken cancellationToken = default)
    {
        var validatorResult = await updateValidator.ValidateAsync(request, cancellationToken);

        if (!validatorResult.IsValid)
        {
            var errors = validatorResult.Errors.Select(error => error.ErrorMessage);
            return Result<GameResponseDto>.Failure("validation_error", string.Join(", ", errors));
        }

        var game = await gameRepository.GetByIdAsync(externalId, cancellationToken)
            ?? throw new NotFoundException(typeof(Game).Name);

        try
        {
            game.Update(request.Name, request.Price, request.LaunchAt, request.MinAge);
            await dbRository.SaveChangesAsync(cancellationToken);
            return Result<GameResponseDto>.Success(game.ToResponse());
        }
        catch (ArgumentException ex)
        {
            logger.LogError(ex, "Erro ao atualizar o game com ID externo: {ExternalId}", externalId);
            throw new DomainValidationException(ex.Message);
        }
    }
}
