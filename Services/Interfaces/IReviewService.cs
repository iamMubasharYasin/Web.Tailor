using WebTailor.Api.Dtos;

namespace WebTailor.Api.Services.Interfaces;

public interface IReviewService
{
    Task<ReviewResponseDto> CreateReviewAsync(
        string userId,
        CreateReviewDto dto);

    Task<List<ReviewResponseDto>> GetTailorReviewsAsync(
        int tailorId);

    Task<ReviewSummaryDto> GetReviewSummaryAsync(
        int tailorId);

    Task<List<ReviewResponseDto>> GetMyReviewsAsync(
        string userId);
}