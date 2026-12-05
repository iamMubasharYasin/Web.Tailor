using Microsoft.EntityFrameworkCore;
using WebTailor.Api.Entities;
using WebTailor.Api.Data;

namespace WebTailor.Api.Data;

public static class MeasurementTemplateSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var templates = new Dictionary<string, string[]>
        {
            {
                "Shalwar Kameez",
                new[]
                {
                    "Chest",
                    "Waist",
                    "Shoulder",
                    "Sleeve Length",
                    "Kameez Length",
                    "Shalwar Length",
                    "Bottom",
                    "Neck"
                }
            },
            {
                "Waistcoat",
                new[]
                {
                    "Chest",
                    "Waist",
                    "Shoulder",
                    "Length",
                    "Neck"
                }
            },
            {
                "Shirt",
                new[]
                {
                    "Chest",
                    "Waist",
                    "Shoulder",
                    "Sleeve Length",
                    "Shirt Length",
                    "Collar",
                    "Cuff"
                }
            },
            {
                "Trouser",
                new[]
                {
                    "Waist",
                    "Hip",
                    "Length",
                    "Thigh",
                    "Bottom",
                    "Inseam"
                }
            }
        };

        await using var transaction =
            await db.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        foreach (var item in templates)
        {
            // Check if system template already exists
            var exists = await db.tbl_MeasurementTemplate
                .AnyAsync(t =>
                    t.IsSystemTemplate &&
                    t.GarmentType == item.Key);

            if (exists)
            {
                continue;
            }

            // Create system template
            var template = new MeasurementTemplate
            {
                TailorProfileId = null,
                TemplateName = item.Key + " Default Template",
                GarmentType = item.Key,
                IsSystemTemplate = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            db.tbl_MeasurementTemplate.Add(template);

            await db.SaveChangesAsync();

            // Create measurement fields
            for (int i = 0; i < item.Value.Length; i++)
            {
                var field = new MeasurementTemplateField
                {
                    MeasurementTemplateId = template.Id,
                    FieldName = item.Value[i],
                    Unit = "Inches",
                    IsRequired = true,
                    DisplayOrder = i + 1,
                    CreatedAt = DateTime.UtcNow
                };

                db.tbl_MeasurementTemplateField.Add(field);
            }

            await db.SaveChangesAsync();
        }

        await transaction.CommitAsync();
    }
}