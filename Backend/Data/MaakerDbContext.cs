namespace Maaker.Data;

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

public partial class MaakerDbContext : DbContext
{
    public MaakerDbContext() { }

    public MaakerDbContext(DbContextOptions<MaakerDbContext> options)
        : base(options) { }

    public virtual DbSet<Customer> Customers { get; set; } = null!;
    public virtual DbSet<Producer> Producers { get; set; } = null!;
    public virtual DbSet<PlaceOfBusiness> PlaceOfBusinesses { get; set; } = null!;
    public virtual DbSet<RekoRing> RekoRings { get; set; } = null!;
    public virtual DbSet<Product> Products { get; set; } = null!;
    public virtual DbSet<Category> Categories { get; set; } = null!;
    public virtual DbSet<Review> Reviews { get; set; } = null!;
    public virtual DbSet<MapElement> MapElements { get; set; } = null!;
    public virtual DbSet<Follow> Follows { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // configure SQL Server here if needed
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // =========================
        // TPT inheritance mapping
        // =========================
        modelBuilder.Entity<FollowableEntity>().ToTable("FollowableEntities");
        modelBuilder.Entity<Customer>().ToTable("Customers");
        modelBuilder.Entity<Producer>().ToTable("Producers");
        modelBuilder.Entity<PlaceOfBusiness>().ToTable("PlaceOfBusinesses");
        modelBuilder.Entity<RekoRing>().ToTable("RekoRings");

        // =========================
        // Follow relationships
        // =========================
        modelBuilder.Entity<Follow>()
            .HasKey(f => f.FollowGuid);

        modelBuilder.Entity<Follow>()
            .HasOne(f => f.OriginNavigation)
            .WithMany(e => e.Following)
            .HasForeignKey(f => f.OriginGuid)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Follow>()
            .HasOne(f => f.FollowedNavigation)
            .WithMany(e => e.Followers)
            .HasForeignKey(f => f.FollowedId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // Product relationships
        // =========================
        modelBuilder.Entity<Product>()
            .HasOne(p => p.Owner)                 // Product -> Producer
            .WithMany(p => p.Products)            // Producer -> Products
            .HasForeignKey(p => p.OwnerGuid)
            .OnDelete(DeleteBehavior.Cascade);    // safe

        modelBuilder.Entity<Product>()
            .HasOne(p => p.CategoryNavigation)   // Product -> Category
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .Property(p => p.PriceSek)
            .HasPrecision(10, 2);

        // =========================
        // Review relationships
        // =========================
        modelBuilder.Entity<Review>()
            .HasOne(r => r.TargetNavigation)
            .WithMany(p => p.ReceivedReviews)
            .HasForeignKey(r => r.ProducerGuid)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.OriginNavigation)
            .WithMany(c => c.CreatedReviews)
            .HasForeignKey(r => r.OriginGuid)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // PlaceOfBusiness ↔ MapElement (1-1)
        // =========================
        modelBuilder.Entity<PlaceOfBusiness>()
            .HasOne(p => p.MapElementNavigation)
            .WithOne(m => m.PlaceOfBusinessNavigation)
            .HasForeignKey<PlaceOfBusiness>(p => p.MapElementGuid)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // Owned types (Coordinate)
        // =========================
        modelBuilder.Entity<FollowableEntity>()
            .OwnsOne(e => e.Coordinates);

        modelBuilder.Entity<MapElement>()
            .OwnsOne(m => m.Location);

        // =========================
        // RekoRing many-to-many relationships
        // =========================
        modelBuilder.Entity<RekoRing>()
            .HasMany(r => r.Admins)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "CustomerRekoRing",
                j => j
                    .HasOne<Customer>()
                    .WithMany()
                    .HasForeignKey("AdminsEntityGuid")
                    .OnDelete(DeleteBehavior.Restrict),
                j => j
                    .HasOne<RekoRing>()
                    .WithMany()
                    .HasForeignKey("RekoRingEntityGuid")
                    .OnDelete(DeleteBehavior.Restrict)
            );

        modelBuilder.Entity<RekoRing>()
            .HasMany(r => r.Producers)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "RekoRingProducer",
                j => j
                    .HasOne<Producer>()
                    .WithMany()
                    .HasForeignKey("ProducerEntityGuid")
                    .OnDelete(DeleteBehavior.Restrict),
                j => j
                    .HasOne<RekoRing>()
                    .WithMany()
                    .HasForeignKey("RekoRingEntityGuid")
                    .OnDelete(DeleteBehavior.Restrict)
            );

        // =========================
        // Partial hook for additional configuration
        // =========================
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}