using HomeFoodapp.Data.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFoodapp.Data.Models;

public class OrderItem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int MealId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    public Order Order { get; set; } = null!;
    public Meal Meal { get; set; } = null!;
}