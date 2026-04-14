namespace Maaker.Data;

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

public partial class MaakerDbContext : DbContext
{
    public MaakerDbContext() { }

    public MaakerDbContext(DbContextOptions<MaakerDbContext> options)
        : base(options) { }

    public virtual DbSet<User> Customers { get; set; } = null!;
    public virtual DbSet<Producer> Producers { get; set; } = null!;
    public virtual DbSet<PlaceOfBusiness> PlaceOfBusinesses { get; set; } = null!;
    public virtual DbSet<RekoRing> RekoRings { get; set; } = null!;
    public virtual DbSet<Product> Products { get; set; } = null!;
    public virtual DbSet<Category> Categories { get; set; } = null!;
    public virtual DbSet<Review> Reviews { get; set; } = null!;
    public virtual DbSet<MapElement> MapElements { get; set; } = null!;
    public virtual DbSet<FollowProducer> Follows { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // configure SQL Server here if needed
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // =========================
        // TPT / table mappings
        // =========================
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<Producer>().ToTable("Producers");
        modelBuilder.Entity<PlaceOfBusiness>().ToTable("PlaceOfBusinesses");
        modelBuilder.Entity<RekoRing>().ToTable("RekoRings");

        // =========================
        // FollowProducer (User -> User)
        // =========================
        modelBuilder.Entity<FollowProducer>(b =>
        {
            b.HasKey(f => f.FollowGuid);

            b.HasOne(f => f.OriginNavigation)
             .WithMany(u => u.Following)
             .HasForeignKey(f => f.OriginGuid)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(f => f.FollowedNavigation)
             .WithMany(u => u.Followers)
             .HasForeignKey(f => f.FollowedId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // FollowPlaceOfBusiness (User -> PlaceOfBusiness)
        // No inverse navigations declared on User/PlaceOfBusiness in pasted models
        // =========================
        modelBuilder.Entity<FollowPlaceOfBusiness>(b =>
        {
            b.HasKey(f => f.FollowGuid);

            b.HasOne(f => f.OriginNavigation)
             .WithMany() // no navigation property on User for place follows
             .HasForeignKey(f => f.OriginGuid)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(f => f.FollowedNavigation)
             .WithMany() // no navigation property on PlaceOfBusiness for followers
             .HasForeignKey(f => f.FollowedId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // Product relationships & properties
        // =========================
        modelBuilder.Entity<Product>(b =>
        {
            b.HasOne(p => p.Owner)
             .WithMany(o => o.Products)
             .HasForeignKey(p => p.OwnerGuid)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(p => p.CategoryNavigation)
             .WithMany(c => c.Products)
             .HasForeignKey(p => p.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);

            b.Property(p => p.PriceSek).HasPrecision(10, 2);
        });

        // =========================
        // Review relationships
        // =========================
        modelBuilder.Entity<Review>(b =>
        {
            b.HasOne(r => r.TargetNavigation)
             .WithMany(p => p.ReceivedReviews)
             .HasForeignKey(r => r.ProducerGuid)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(r => r.OriginNavigation)
             .WithMany(u => u.CreatedReviews)
             .HasForeignKey(r => r.OriginGuid)
             .OnDelete(DeleteBehavior.Restrict);

            b.Property(r => r.Content).HasMaxLength(1000);
        });

        // =========================
        // PlaceOfBusiness ↔ MapElement (1-1)
        // =========================
        modelBuilder.Entity<PlaceOfBusiness>()
            .HasOne(p => p.MapElementNavigation)
            .WithOne(m => m.PlaceOfBusinessNavigation)
            .HasForeignKey<PlaceOfBusiness>(p => p.MapElementGuid)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // Owned types
        // =========================
        modelBuilder.Entity<PlaceOfBusiness>().OwnsOne(p => p.Coordinates);
        modelBuilder.Entity<MapElement>().OwnsOne(m => m.Location);

        // =========================
        // RekoRing many-to-many
        // - Admins: RekoRing <-> User
        // - Producers: RekoRing <-> Producer
        // =========================
        modelBuilder.Entity<RekoRing>()
            .HasMany(r => r.Admins)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "RekoRingAdmin",
                j => j.HasOne<User>().WithMany().HasForeignKey("AdminUserGuid").OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne<RekoRing>().WithMany().HasForeignKey("RekoRingEntityGuid").OnDelete(DeleteBehavior.Restrict)
            );

        modelBuilder.Entity<RekoRing>()
            .HasMany(r => r.Producers)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "RekoRingProducer",
                j => j.HasOne<Producer>().WithMany().HasForeignKey("ProducerEntityGuid").OnDelete(DeleteBehavior.Restrict),
                j => j.HasOne<RekoRing>().WithMany().HasForeignKey("RekoRingEntityGuid").OnDelete(DeleteBehavior.Restrict)
            );

        // Partial hook for further customizations / migrations
        OnModelCreatingPartial(modelBuilder);

        modelBuilder.Entity<User>().HasIndex(u => u.Subject).IsUnique();
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
