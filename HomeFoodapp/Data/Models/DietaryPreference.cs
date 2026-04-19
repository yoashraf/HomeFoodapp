using System.ComponentModel.DataAnnotations;

namespace HomeFoodapp.Data.Models;

public class DietaryPreference
{
    public int PreferenceId { get; set; }

    public int UserId { get; set; }

    [Required, MaxLength(50)]
    public string DietType { get; set; } = null!;

    public User User { get; set; } = null!;
}