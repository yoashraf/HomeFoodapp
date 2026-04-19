using HomeFoodapp.Data.Models;

namespace HomeFoodapp.Data.Models;

public class Customer
{
    public int CustomerId { get; set; }

    public int UserId { get; set; }

    public int AddressId { get; set; }

    public User User { get; set; } = null!;
    public Address Address { get; set; } = null!;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<SavedChef> SavedChefs { get; set; } = new List<SavedChef>();
    public ICollection<WishlistRequest> WishlistRequests { get; set; } = new List<WishlistRequest>();
}