using FiapCloudGames.Application.DTOs;
using FiapCloudGames.Application.Results;

namespace FiapCloudGames.Application.Interfaces;

public interface IPurchaseService
{
    Task<Result<PurchaseResponseDto>> PurchaseAsync(CreatePurchaseRequestDto request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<PurchaseResponseDto>>> GetMyPurchasesAsync(CancellationToken cancellationToken = default);
}
