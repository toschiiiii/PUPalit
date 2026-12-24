using Microsoft.EntityFrameworkCore;
using PUPalit.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace PUPalit.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Listing> Listings => Set<Listing>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Report> Reports => Set<Report>();

    public DbSet<MeetupLocation> MeetupLocations => Set<MeetupLocation>();

    public DbSet<LagoonZone> LagoonZones => Set<LagoonZone>();

    public DbSet<CampusEvent> CampusEvents => Set<CampusEvent>();

    public DbSet<ListingPhoto> ListingPhotos => Set<ListingPhoto>();

    public DbSet<SellerProfile> SellerProfiles => Set<SellerProfile>();

    public DbSet<SellerSchedule> SellerSchedules => Set<SellerSchedule>();

    public DbSet<Message> Messages => Set<Message>();

    public DbSet<Offer> Offers => Set<Offer>();

    public DbSet<LookingForPost> LookingForPosts => Set<LookingForPost>();

    public DbSet<LookingForResponse> LookingForResponses => Set<LookingForResponse>();
    
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();

    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // One account per student ID
        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(u => u.StudentId)
            .IsUnique();

        // Unique profile handle per account
        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(u => u.ProfileHandle)
            .IsUnique();


        // User can save the same listing only once
        modelBuilder.Entity<WishlistItem>()
            .HasIndex(w => new { w.UserId, w.ListingId })
            .IsUnique();

        // Allow multiple categories per seller profile
        modelBuilder.Entity<SellerProfile>()
            .HasMany(s => s.Categories)
            .WithMany();

        modelBuilder.Entity<SellerSchedule>()
            .HasOne(s => s.SellerProfile)
            .WithMany(p => p.Schedules)
            .HasForeignKey(s => s.SellerProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SellerSchedule>()
            .HasOne(s => s.LagoonZone)
            .WithMany()
            .HasForeignKey(s => s.LagoonZoneId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Textbooks" },
            new Category { Id = 2, Name = "Uniforms" },
            new Category { Id = 3, Name = "Gadgets" },
            new Category { Id = 4, Name = "Food" },
            new Category { Id = 5, Name = "Flowers" },
            new Category { Id = 6, Name = "Crochet" },
            new Category { Id = 7, Name = "Keychains" },
            new Category { Id = 8, Name = "Other" });
    }
}