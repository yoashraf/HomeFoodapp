using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFoodapp.Data.Models;

public class ChefProfile
{
    public int ChefId { get; set; }

    public int UserId { get; set; }

    public int AddressId { get; set; }

    public string? Specialties { get; set; }

    public int DailyCapacity { get; set; }

    [Required, MaxLength(100)]
    public string WorkingHours { get; set; } = null!;

    [Column(TypeName = "decimal(3,2)")]
    public decimal Rating { get; set; }

    public User User { get; set; } = null!;
    public Address Address { get; set; } = null!;

    public ICollection<Meal> Meals { get; set; } = new List<Meal>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<SavedChef> SavedByCustomers { get; set; } = new List<SavedChef>();
}