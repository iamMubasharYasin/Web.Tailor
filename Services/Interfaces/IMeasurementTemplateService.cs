using WebTailor.Api.Dtos;

namespace WebTailor.Api.Services.Interfaces;

public interface IMeasurementTemplateService
{
    Task<MeasurementTemplateResponseDto> CreateTemplateAsync(
        string userId,
        CreateMeasurementTemplateDto dto
    );

    Task<List<MeasurementTemplateResponseDto>> GetTemplatesAsync(
        string userId
    );

    Task<MeasurementTemplateResponseDto> GetTemplateByIdAsync(
        string userId,
        int templateId
    );

    Task<MeasurementTemplateResponseDto> UpdateTemplateAsync(
        string userId,
        int templateId,
        CreateMeasurementTemplateDto dto
    );

    Task DeactivateTemplateAsync(
        string userId,
        int templateId
    );
}