using WebTailor.Api.Dtos;

namespace WebTailor.Api.Services.Interfaces;

public interface ITailorDashboardService
{
    Task<TailorDashboardResponseDto>
        GetDashboardAsync(string userId);
}