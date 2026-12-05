using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WebTailor.Api.Entities;

public class UrgentRequest
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string GarmentType { get; set; } = string.Empty;

    public DateOnly Deadline { get; set; }

    [Precision(12, 2)]
    public decimal Budget { get; set; }

    [MaxLength(1000)]
    public string? Instructions { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "Open";

    [JsonIgnore]
    public string? CustomerId { get; set; }

    [JsonIgnore]
    public AppUser? Customer { get; set; }
}
