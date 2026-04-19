using System.ComponentModel.DataAnnotations;

namespace HomeFoodapp.Data.Models;

public class MealCategory
{
    public int CategoryId { get; set; }

    [Required, MaxLength(100)]
    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public ICollection<Meal> Meals { get; set; } = new List<Meal>();
}