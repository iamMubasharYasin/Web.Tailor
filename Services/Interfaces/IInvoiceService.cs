using WebTailor.Api.Dtos;

namespace WebTailor.Api.Services.Interfaces;

public interface IInvoiceService
{
    Task<InvoiceResponseDto> GetInvoiceAsync(
        string userId,
        int orderId);
}