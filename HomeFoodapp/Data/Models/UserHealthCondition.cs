using HomeFoodapp.Data.Models;

namespace HomeFoodapp.Data.Models;

public class UserHealthCondition
{
    public int UserConditionId { get; set; }

    public int UserId { get; set; }

    public int ConditionId { get; set; }

    public DateTime DiagnosedDate { get; set; }

    public User User { get; set; } = null!;
    public HealthCondition Condition { get; set; } = null!;
}