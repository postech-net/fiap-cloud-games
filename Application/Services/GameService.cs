using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Interfaces;
using FiapCloudGames.Application.Mappings;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Entities;
using FiapCloudGames.Domain.Exceptions;
using FiapCloudGames.Infrastructure.Data.Interfaces;

namespace FiapCloudGames.Application.Services;

public class GameService(IGameRepository gameRepository, IDbRepository dbRository) : IGameService
{
    public Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken = default) =>
        gameRepository.GetAllAsync(cancellationToken);

    public async Task<Result<GameResponseDto>> GetByIdAsync(Guid externalId, CancellationToken cancellationToken = default)
    {
        var game = await gameRepository.GetByIdAsync(externalId, cancellationToken);

        return game is null
            ? throw new NotFoundException(nameof(Game)) : Result<GameResponseDto>.Success(game.ToResponse());
    }

    public async Task<Result<GameResponseDto>> CreateAsync(CreateGameRequestDTO request, CancellationToken cancellationToken = default)
    {
        try
        {
            var game = Game.Create(request.Name, request.Price, request.LaunchAt, request.MinAge);
            await gameRepository.AddAsync(game, cancellationToken);
            await dbRository.SaveChangesAsync(cancellationToken);
            return Result<GameResponseDto>.Success(game.ToResponse());
        }
        catch (Exception ex)
        {
            throw new BusinessException($"Criação de Game falhou com erro: {ex.Message}");
        }
    }

    public async Task<Result<GameResponseDto>> UpdateAsync(Guid externalId, UpdateGameRequestDTO request, CancellationToken cancellationToken = default)
    {
        var game = await gameRepository.GetByIdAsync(externalId, cancellationToken)
            ?? throw new NotFoundException(typeof(Game).Name);

        try
        {
            game.Update(request.Name, request.Price, request.LaunchAt, request.MinAge);
            await dbRository.SaveChangesAsync(cancellationToken);
            return Result<GameResponseDto>.Success(game.ToResponse());
        }
        catch (Exception ex)
        {
            throw new BusinessException($"Atualização de Game falhou com erro: {ex.Message}");
        }
    }
}
