using System.ComponentModel.DataAnnotations;

namespace HomeFoodapp.Data.Models;

public class Allergy
{
    public int AllergyId { get; set; }

    [Required, MaxLength(100)]
    public string AllergyName { get; set; } = null!;

    [MaxLength(50)]
    public string? Severity { get; set; }

    public ICollection<UserAllergy> UserAllergies { get; set; } = new List<UserAllergy>();
}