using System.ComponentModel.DataAnnotations;

namespace HomeFoodapp.Data.Models;

public class User
{
    public int UserId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = null!;

    [Required, MaxLength(150)]
    public string Email { get; set; } = null!;

    [Required, MaxLength(30)]
    public string Phone { get; set; } = null!;

    [Required, MaxLength(255)]
    public string Password { get; set; } = null!;

    [Required, MaxLength(20)]
    public string Role { get; set; } = null!; // customer / cook / admin

    public DateTime CreatedAt { get; set; }

    public Customer? Customer { get; set; }
    public ChefProfile? ChefProfile { get; set; }

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<DietaryPreference> DietaryPreferences { get; set; } = new List<DietaryPreference>();
    public ICollection<UserAllergy> UserAllergies { get; set; } = new List<UserAllergy>();
    public ICollection<UserHealthCondition> UserHealthConditions { get; set; } = new List<UserHealthCondition>();
}