namespace HomeFoodapp.Data.Models;

public class UserAllergy
{
    public int UserAllergyId { get; set; }

    public int UserId { get; set; }

    public int AllergyId { get; set; }

    public string? Notes { get; set; }

    public User User { get; set; } = null!;
    public Allergy Allergy { get; set; } = null!;
}