using Microsoft.EntityFrameworkCore;
using WebTailor.Api.Data;
using WebTailor.Api.Dtos;
using WebTailor.Api.Entities;
using WebTailor.Api.Services.Interfaces;

namespace WebTailor.Api.Services;

public class MeasurementTemplateService
    : IMeasurementTemplateService
{
    private readonly AppDbContext _db;

    public MeasurementTemplateService(AppDbContext db)
    {
        _db = db;
    }

    // Verify approved tailor
    private async Task<TailorProfile> GetTailorAsync(
        string userId)
    {
        var tailor = await _db.tbl_TailorProfile
            .FirstOrDefaultAsync(t =>
                t.UserId == userId &&
                t.ApprovalStatus == "Approved" &&
                t.City == "Kotli");

        if (tailor == null)
        {
            throw new UnauthorizedAccessException(
                "Approved tailor account required.");
        }

        return tailor;
    }

    // Validate measurement fields
    private static void ValidateFields(
        List<MeasurementTemplateFieldDto> fields)
    {
        if (fields == null || fields.Count == 0 ||
            fields.Count > 100)
        {
            throw new ArgumentException(
                "Template must contain 1 to 100 fields.");
        }

        var names = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var field in fields)
        {
            if (field == null ||
                string.IsNullOrWhiteSpace(field.FieldName))
            {
                throw new ArgumentException(
                    "Measurement field name is required.");
            }

            if (!names.Add(field.FieldName.Trim()))
            {
                throw new ArgumentException(
                    "Duplicate measurement fields are not allowed.");
            }

            if (field.Unit != "Inches" &&
                field.Unit != "Centimeters")
            {
                throw new ArgumentException(
                    "Invalid measurement unit.");
            }

            if (field.DisplayOrder < 1 ||
                field.DisplayOrder > 100)
            {
                throw new ArgumentException(
                    "Invalid display order.");
            }
        }
    }

    // Create custom template
    public async Task<MeasurementTemplateResponseDto>
        CreateTemplateAsync(
            string userId,
            CreateMeasurementTemplateDto dto)
    {
        var tailor = await GetTailorAsync(userId);

        ValidateFields(dto.Fields);

        await using var transaction =
            await _db.Database.BeginTransactionAsync();

        var template = new MeasurementTemplate
        {
            TailorProfileId = tailor.Id,
            TemplateName = dto.TemplateName.Trim(),
            GarmentType = dto.GarmentType.Trim(),
            IsSystemTemplate = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.tbl_MeasurementTemplate.Add(template);

        await _db.SaveChangesAsync();

        foreach (var field in dto.Fields)
        {
            var templateField = new MeasurementTemplateField
            {
                MeasurementTemplateId = template.Id,
                FieldName = field.FieldName.Trim(),
                Unit = field.Unit,
                IsRequired = field.IsRequired,
                DisplayOrder = field.DisplayOrder,
                CreatedAt = DateTime.UtcNow
            };

            _db.tbl_MeasurementTemplateField
                .Add(templateField);
        }

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();

        return await MapTemplateAsync(template);
    }

    // Get available templates
    public async Task<List<MeasurementTemplateResponseDto>>
        GetTemplatesAsync(string userId)
    {
        var tailor = await GetTailorAsync(userId);

        var templates = await _db.tbl_MeasurementTemplate
            .AsNoTracking()
            .Where(t =>
                t.IsActive &&
                (t.IsSystemTemplate ||
                 t.TailorProfileId == tailor.Id))
            .OrderBy(t => t.TemplateName)
            .ToListAsync();

        var result =
            new List<MeasurementTemplateResponseDto>();

        foreach (var template in templates)
        {
            result.Add(await MapTemplateAsync(template));
        }

        return result;
    }

    // Get template by ID
    public async Task<MeasurementTemplateResponseDto>
        GetTemplateByIdAsync(
            string userId,
            int templateId)
    {
        var tailor = await GetTailorAsync(userId);

        var template = await _db.tbl_MeasurementTemplate
            .AsNoTracking()
            .FirstOrDefaultAsync(t =>
                t.Id == templateId &&
                t.IsActive &&
                (t.IsSystemTemplate ||
                 t.TailorProfileId == tailor.Id));

        if (template == null)
        {
            throw new KeyNotFoundException(
                "Measurement template not found.");
        }

        return await MapTemplateAsync(template);
    }

    // Update custom template
    public async Task<MeasurementTemplateResponseDto>
        UpdateTemplateAsync(
            string userId,
            int templateId,
            CreateMeasurementTemplateDto dto)
    {
        var tailor = await GetTailorAsync(userId);

        ValidateFields(dto.Fields);

        await using var transaction =
            await _db.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var template = await _db.tbl_MeasurementTemplate
            .FirstOrDefaultAsync(t =>
                t.Id == templateId &&
                t.TailorProfileId == tailor.Id &&
                !t.IsSystemTemplate &&
                t.IsActive);

        if (template == null)
        {
            throw new KeyNotFoundException(
                "Editable template not found.");
        }

        template.TemplateName = dto.TemplateName.Trim();
        template.GarmentType = dto.GarmentType.Trim();

        // Remove previous template fields
        await _db.tbl_MeasurementTemplateField
            .Where(f =>
                f.MeasurementTemplateId == templateId)
            .ExecuteDeleteAsync();

        // Add updated template fields
        foreach (var field in dto.Fields)
        {
            var newField = new MeasurementTemplateField
            {
                MeasurementTemplateId = template.Id,
                FieldName = field.FieldName.Trim(),
                Unit = field.Unit,
                IsRequired = field.IsRequired,
                DisplayOrder = field.DisplayOrder,
                CreatedAt = DateTime.UtcNow
            };

            _db.tbl_MeasurementTemplateField.Add(newField);
        }

        await _db.SaveChangesAsync();

        await transaction.CommitAsync();

        return await MapTemplateAsync(template);
    }

    // Deactivate custom template
    public async Task DeactivateTemplateAsync(
        string userId,
        int templateId)
    {
        var tailor = await GetTailorAsync(userId);

        var affectedRows = await _db.tbl_MeasurementTemplate
            .Where(t =>
                t.Id == templateId &&
                t.TailorProfileId == tailor.Id &&
                !t.IsSystemTemplate &&
                t.IsActive)
            .ExecuteUpdateAsync(setters =>
                setters.SetProperty(
                    t => t.IsActive, false));

        if (affectedRows == 0)
        {
            throw new KeyNotFoundException(
                "Active custom template not found.");
        }
    }

    // Convert Entity into Response DTO
    private async Task<MeasurementTemplateResponseDto>
        MapTemplateAsync(MeasurementTemplate template)
    {
        var fields = await _db.tbl_MeasurementTemplateField
            .AsNoTracking()
            .Where(f =>
                f.MeasurementTemplateId == template.Id)
            .OrderBy(f => f.DisplayOrder)
            .ThenBy(f => f.Id)
            .Select(f => new MeasurementTemplateFieldDto
            {
                FieldName = f.FieldName,
                Unit = f.Unit,
                IsRequired = f.IsRequired,
                DisplayOrder = f.DisplayOrder
            })
            .ToListAsync();

        return new MeasurementTemplateResponseDto
        {
            Id = template.Id,
            TailorProfileId = template.TailorProfileId,
            TemplateName = template.TemplateName,
            GarmentType = template.GarmentType,
            IsSystemTemplate = template.IsSystemTemplate,
            IsActive = template.IsActive,
            CreatedAt = template.CreatedAt,
            Fields = fields
        };
    }
}