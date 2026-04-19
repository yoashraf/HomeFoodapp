using HomeFoodapp.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace HomeFoodapp.Data.Models;

public class WishlistRequest
{
    public int RequestId { get; set; }

    public int CustomerId { get; set; }

    [Required, MaxLength(150)]
    public string MealName { get; set; } = null!;

    [MaxLength(80)]
    public string? Category { get; set; }

    public string? Details { get; set; }

    [Required, MaxLength(50)]
    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public Customer Customer { get; set; } = null!;
}