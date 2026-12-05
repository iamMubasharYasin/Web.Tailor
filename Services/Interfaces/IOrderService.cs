using WebTailor.Api.Dtos;

namespace WebTailor.Api.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> AcceptOfferAsync(
        string customerId,
        AcceptOfferDto dto);

    Task<List<OrderResponseDto>> GetCustomerOrdersAsync(
        string customerId);

    Task<List<OrderResponseDto>> GetTailorOrdersAsync(
        string userId);
}