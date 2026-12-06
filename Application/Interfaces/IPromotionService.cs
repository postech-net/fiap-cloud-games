using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Results;

namespace FiapCloudGames.Application.Interfaces;

public interface IPromotionService
{
    Task<Result<IReadOnlyList<PromotionResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<PromotionResponseDto>> GetByIdAsync(Guid externalId, CancellationToken cancellationToken = default);
    Task<Result<PromotionResponseDto>> CreateAsync(CreatePromotionRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<PromotionResponseDto>> UpdateAsync(Guid externalId, UpdatePromotionRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAsync(Guid externalId, CancellationToken cancellationToken = default);
}
