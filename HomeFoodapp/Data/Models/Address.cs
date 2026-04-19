using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeFoodapp.Data.Models;

public class Address
{
    public int AddressId { get; set; }

    [Required, MaxLength(100)]
    public string Governorate { get; set; } = null!;

    [Required, MaxLength(100)]
    public string City { get; set; } = null!;

    [MaxLength(100)]
    public string? Area { get; set; }

    [MaxLength(200)]
    public string? Street { get; set; }

    [MaxLength(50)]
    public string? BuildingNumber { get; set; }

    [MaxLength(50)]
    public string? Floor { get; set; }

    [MaxLength(50)]
    public string? ApartmentNumber { get; set; }

    [MaxLength(250)]
    public string? Landmark { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal? Latitude { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal? Longitude { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<ChefProfile> ChefProfiles { get; set; } = new List<ChefProfile>();
}