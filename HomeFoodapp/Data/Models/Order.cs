using HomeFoodapp.Data.Models;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFoodapp.Data.Models;

public class Order
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public int ChefId { get; set; }

    [Required, MaxLength(50)]
    public string Status { get; set; } = null!;

    [Column(TypeName = "decimal(10,2)")]
    public decimal TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public Customer Customer { get; set; } = null!;
    public ChefProfile Chef { get; set; } = null!;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public Payment? Payment { get; set; }
    public Review? Review { get; set; }
}