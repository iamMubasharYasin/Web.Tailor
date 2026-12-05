using WebTailor.Api.Dtos;

namespace WebTailor.Api.Services.Interfaces;

public interface ILocalOrderService
{
    Task<LocalOrderResponseDto> CreateOrderAsync(
        string userId, CreateLocalOrderDto dto);

    Task<List<LocalOrderResponseDto>> GetOrdersAsync(
        string userId);

    Task<LocalOrderResponseDto> GetOrderByIdAsync(
        string userId, int orderId);

    Task<LocalOrderResponseDto> UpdatePaymentAsync(
    string userId,
    int orderId,
    UpdateOrderPaymentDto dto);

    Task<LocalOrderResponseDto> UpdateGarmentStatusAsync(
        string userId,
        int orderId,
        int garmentId,
        UpdateGarmentStatusDto dto);

    Task<LocalOrderResponseDto> CancelOrderAsync(
        string userId,
        int orderId);

    Task<List<LocalCustomerResponseDto>> SearchCustomersAsync(
    string userId,
    string search);

    Task<List<LocalOrderResponseDto>> GetCustomerHistoryAsync(
        string userId,
        string phoneNumber);

    Task<LocalOrderResponseDto>
    CompleteMarketplaceOrderAsync(
        string userId,
        int orderId,
        CompleteMarketplaceOrderDto dto);
}