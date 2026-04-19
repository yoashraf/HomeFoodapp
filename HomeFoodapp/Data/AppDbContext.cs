using HomeFoodapp.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeFoodapp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<ChefProfile> ChefProfiles => Set<ChefProfile>();
    public DbSet<MealCategory> MealCategories => Set<MealCategory>();
    public DbSet<Meal> Meals => Set<Meal>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<WishlistRequest> WishlistRequests => Set<WishlistRequest>();
    public DbSet<SavedChef> SavedChefs => Set<SavedChef>();
    public DbSet<Allergy> Allergies => Set<Allergy>();
    public DbSet<UserAllergy> UserAllergies => Set<UserAllergy>();
    public DbSet<HealthCondition> HealthConditions => Set<HealthCondition>();
    public DbSet<UserHealthCondition> UserHealthConditions => Set<UserHealthCondition>();
    public DbSet<DietaryPreference> DietaryPreferences => Set<DietaryPreference>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}