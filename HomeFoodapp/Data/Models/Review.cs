using System.ComponentModel.DataAnnotations;

namespace HomeFoodapp.Data.Models;

public class Review
{
    public int ReviewId { get; set; }

    public int OrderId { get; set; }

    public int Rating { get; set; }

    public string? Comment { get; set; }

    [Required, MaxLength(50)]
    public string Type { get; set; } = null!;

    public Order Order { get; set; } = null!;
}