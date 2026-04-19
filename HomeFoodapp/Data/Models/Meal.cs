using HomeFoodapp.Data.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFoodapp.Data.Models;

public class Meal
{
    public int MealId { get; set; }

    public int ChefId { get; set; }

    public int CategoryId { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public string? Ingredients { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsAvailable { get; set; }

    public DateTime CreatedAt { get; set; }

    public ChefProfile Chef { get; set; } = null!;
    public MealCategory Category { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}