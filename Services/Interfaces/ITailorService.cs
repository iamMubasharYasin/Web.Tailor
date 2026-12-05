using Microsoft.AspNetCore.Identity;
using WebTailor.Api.Dtos;

namespace WebTailor.Api.Services.Interfaces;

public interface ITailorService
{
    Task<IdentityResult> RegisterTailorAsync(
        TailorRegisterDto dto);

    Task<List<PendingTailorDto>> GetPendingTailorsAsync();

    Task<bool> ApproveTailorAsync(int id);
    Task<bool> RejectTailorAsync(int id);
}
