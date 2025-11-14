using LoyaltyCards.Application.DTOs.Business;

namespace LoyaltyCards.Application.Interfaces;

public interface IBusinessService
{
    Task<BusinessDto> CreateBusinessAsync(CreateBusinessRequest request, Guid ownerId, CancellationToken cancellationToken = default);
    Task<BusinessDto?> GetBusinessByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<BusinessDto>> GetAllBusinessesAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<BusinessDto>> GetUserBusinessesAsync(Guid userId, CancellationToken cancellationToken = default);
}
