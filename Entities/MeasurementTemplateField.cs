using System.ComponentModel.DataAnnotations;

namespace WebTailor.Api.Entities;

public class MeasurementTemplateField
{
    [Key]
    public int Id { get; set; }

    // Template relationship
    public int MeasurementTemplateId { get; set; }

    public MeasurementTemplate MeasurementTemplate { get; set; } = null!;

    // Field details
    [Required]
    [StringLength(100)]
    public string FieldName { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Unit { get; set; } = "Inches";

    public bool IsRequired { get; set; } = true;

    public int DisplayOrder { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}