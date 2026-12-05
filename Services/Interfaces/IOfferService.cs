using WebTailor.Api.Dtos;

namespace WebTailor.Api.Services.Interfaces;

public interface IOfferService
{
    Task<OfferResponseDto> CreateOfferAsync(
        string userId,
        CreateOfferDto dto);

    Task<List<OfferResponseDto>> GetCustomerOffersAsync(
    string customerId, int requestId);
}