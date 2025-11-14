using LoyaltyCards.Application.DTOs.Business;
using LoyaltyCards.Application.Interfaces;
using LoyaltyCards.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoyaltyCards.Infrastructure.Services;

public class BusinessService : IBusinessService
{
    private readonly IUnitOfWork _unitOfWork;

    public BusinessService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<BusinessDto> CreateBusinessAsync(CreateBusinessRequest request, Guid ownerId, CancellationToken cancellationToken = default)
    {
        var business = new Business
        {
            Name = request.Name,
            Description = request.Description,
            Type = request.Type,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            City = request.City,
            INN = request.INN,
            LegalName = request.LegalName,
            OwnerId = ownerId,
            IsActive = true
        };

        await _unitOfWork.Businesses.AddAsync(business, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(business);
    }

    public async Task<BusinessDto?> GetBusinessByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var business = await _unitOfWork.Businesses.GetByIdAsync(id, cancellationToken);
        return business == null ? null : MapToDto(business);
    }

    public async Task<IEnumerable<BusinessDto>> GetAllBusinessesAsync(CancellationToken cancellationToken = default)
    {
        var businesses = await _unitOfWork.Businesses.FindAsync(b => b.IsActive, cancellationToken);
        return businesses.Select(MapToDto);
    }

    public async Task<IEnumerable<BusinessDto>> GetUserBusinessesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var businesses = await _unitOfWork.Businesses.FindAsync(b => b.OwnerId == userId, cancellationToken);
        return businesses.Select(MapToDto);
    }

    private static BusinessDto MapToDto(Business business)
    {
        return new BusinessDto
        {
            Id = business.Id,
            Name = business.Name,
            Description = business.Description,
            Type = business.Type,
            LogoUrl = business.LogoUrl,
            CoverImageUrl = business.CoverImageUrl,
            Email = business.Email,
            PhoneNumber = business.PhoneNumber,
            Address = business.Address,
            City = business.City,
            IsVerified = business.IsVerified,
            IsActive = business.IsActive,
            CreatedAt = business.CreatedAt
        };
    }
}
