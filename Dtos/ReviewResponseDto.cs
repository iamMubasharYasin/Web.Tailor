namespace WebTailor.Api.Dtos;

public class ReviewResponseDto
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int TailorProfileId { get; set; }

    public string? CustomerName { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }
}