using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Business> Businesses { get; set; }
    public DbSet<Offer> Offers { get; set; }
    public DbSet<OfferSlot> OfferSlots { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Offer>()
            .Property(o => o.OriginalPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Offer>()
            .Property(o => o.OfferPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Offer>()
            .Property(o => o.DiscountPercentage)
            .HasColumnType("decimal(18,2)");
    }
}