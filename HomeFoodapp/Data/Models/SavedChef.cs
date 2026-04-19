using HomeFoodapp.Data.Models;

namespace HomeFoodapp.Data.Models;

public class SavedChef
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int ChefId { get; set; }

    public Customer Customer { get; set; } = null!;
    public ChefProfile Chef { get; set; } = null!;
}