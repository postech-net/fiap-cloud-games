using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Results;
using FiapCloudGames.Domain.Entities;

namespace FiapCloudGames.Application.Interfaces;

public interface IGameService
{
    Task<Result<GameResponseDto>> UpdateAsync(long id, UpdateGameRequestDTO request, CancellationToken cancellationToken = default);
    Task<Result<GameResponseDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<GameResponseDto>> CreateAsync(CreateGameRequestDTO game, CancellationToken cancellationToken = default);
}
