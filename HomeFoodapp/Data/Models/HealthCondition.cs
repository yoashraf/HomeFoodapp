using HomeFoodapp.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace HomeFoodapp.Data.Models;

public class HealthCondition
{
    public int ConditionId { get; set; }

    [Required, MaxLength(100)]
    public string ConditionName { get; set; } = null!;

    public string? Description { get; set; }

    public ICollection<UserHealthCondition> UserHealthConditions { get; set; } = new List<UserHealthCondition>();
}