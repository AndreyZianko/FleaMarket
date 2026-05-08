using Microsoft.EntityFrameworkCore;
using FleaMarket.API.Models;

namespace FleaMarket.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Listing> Listings => Set<Listing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics", Description = "Phones, computers, gadgets and more" },
            new Category { Id = 2, Name = "Clothing", Description = "Clothes, shoes and accessories" },
            new Category { Id = 3, Name = "Furniture", Description = "Home and office furniture" },
            new Category { Id = 4, Name = "Books", Description = "Books, magazines and comics" },
            new Category { Id = 5, Name = "Toys", Description = "Toys and games for all ages" },
            new Category { Id = 6, Name = "Sports", Description = "Sports equipment and outdoor gear" }
        );

        modelBuilder.Entity<Listing>().HasData(
            new Listing
            {
                Id = 1,
                Title = "Samsung Galaxy S21",
                Description = "Used for 6 months, excellent condition. Comes with original charger.",
                Price = 350.00m,
                SellerName = "John Doe",
                SellerEmail = "john@example.com",
                CategoryId = 1,
                Status = ListingStatus.Active,
                CreatedAt = new DateTime(2024, 1, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new Listing
            {
                Id = 2,
                Title = "Leather Jacket",
                Description = "Genuine leather jacket, size M. Only worn a few times.",
                Price = 80.00m,
                SellerName = "Jane Smith",
                SellerEmail = "jane@example.com",
                CategoryId = 2,
                Status = ListingStatus.Active,
                CreatedAt = new DateTime(2024, 1, 12, 0, 0, 0, DateTimeKind.Utc)
            },
            new Listing
            {
                Id = 3,
                Title = "IKEA Desk",
                Description = "White IKEA desk, 140x60cm. Minor scratches on surface.",
                Price = 45.00m,
                SellerName = "Bob Wilson",
                SellerEmail = "bob@example.com",
                CategoryId = 3,
                Status = ListingStatus.Active,
                CreatedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<Listing>()
            .Property(l => l.Price)
            .HasColumnType("decimal(18,2)");
    }
}
