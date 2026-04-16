namespace Maaker.Data;

using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

public partial class MaakerDbContext : DbContext
{
    public MaakerDbContext() { }

    public MaakerDbContext(DbContextOptions<MaakerDbContext> options)
        : base(options) { }

    public virtual DbSet<User> Users { get; set; } = null!;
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
        base.OnModelCreating(modelBuilder);

        // =========================
        // TPT / table mappings
        // =========================
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<Producer>().ToTable("Producers");
        modelBuilder.Entity<PlaceOfBusiness>().ToTable("PlaceOfBusinesses");
        modelBuilder.Entity<RekoRing>().ToTable("RekoRings");

        // =========================
        // User entity configuration
        // =========================
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.UserGuid);
            entity.HasIndex(u => u.SubjectId).IsUnique(); // Ensure SubjectId is unique
            entity.Property(u => u.DisplayName).HasMaxLength(100);
            entity.Property(u => u.FirstName).HasMaxLength(100);
            entity.Property(u => u.LastName).HasMaxLength(100);

            // Configure OptionalUserParameters as an owned entity
            entity.OwnsOne(u => u.OptionalUserParameters, op =>
            {
                op.Property(o => o.ContactEmail).HasColumnName("ContactEmails");
                op.Property(o => o.PhoneNumber).HasColumnName("PhoneNumbers");
                op.Property(o => o.Address).HasColumnName("Addresses");
            });
        });

        // =========================
        // FollowProducer (User -> User)
        // =========================
        modelBuilder.Entity<FollowProducer>(b =>
        {
            b.HasKey(fp => fp.FollowGuid);
            b.HasOne(fp => fp.OriginNavigation)
             .WithMany(u => u.Following)
             .HasForeignKey(fp => fp.OriginGuid)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(fp => fp.FollowedNavigation)
             .WithMany(u => u.Followers)
             .HasForeignKey(fp => fp.FollowedId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // FollowPlaceOfBusiness (User -> PlaceOfBusiness)
        // =========================
        modelBuilder.Entity<FollowPlaceOfBusiness>(b =>
        {
            b.HasKey(fpb => fpb.FollowGuid);
            b.HasOne(fpb => fpb.OriginNavigation)
             .WithMany()
             .HasForeignKey(fpb => fpb.OriginGuid)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(fpb => fpb.FollowedNavigation)
             .WithMany()
             .HasForeignKey(fpb => fpb.FollowedId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // Product relationships & properties
        // =========================
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductGuid);
            entity.Property(p => p.Title).HasMaxLength(100);
            entity.Property(p => p.ImagePath).HasMaxLength(5000);
            entity.Property(p => p.Note).HasMaxLength(1000);

            entity.Property(p => p.PriceSek).HasColumnType("decimal(18,2)"); // Specify precision and scale

            entity.HasOne(p => p.Owner)
             .WithMany(pr => pr.Products)
             .HasForeignKey(p => p.OwnerGuid)
             .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.CategoryNavigation)
             .WithMany(c => c.Products)
             .HasForeignKey(p => p.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // MapElement relationships
        // =========================
        modelBuilder.Entity<MapElement>(entity =>
        {
            entity.HasKey(me => me.MapElementGuid);

            entity.HasOne(me => me.PlaceOfBusinessNavigation)
             .WithOne(pob => pob.MapElementNavigation)
             .HasForeignKey<PlaceOfBusiness>(pob => pob.MapElementGuid)
             .OnDelete(DeleteBehavior.Cascade);

            entity.OwnsOne(me => me.Location, coord =>
            {
                coord.Property(c => c.Latitude).HasColumnName("Coordinates_Latitude");
                coord.Property(c => c.Longitude).HasColumnName("Coordinates_Longitude");
            });
        });

        // =========================
        // PlaceOfBusiness relationships
        // =========================
        modelBuilder.Entity<PlaceOfBusiness>(entity =>
        {
            entity.HasKey(pob => pob.BusinessGuid); // Explicitly configure primary key

            entity.OwnsOne(pob => pob.Coordinates, coord =>
            {
                coord.Property(c => c.Latitude).HasColumnName("Coordinates_Latitude");
                coord.Property(c => c.Longitude).HasColumnName("Coordinates_Longitude");
            });
        });

        // =========================
        // RekoRing relationships
        // =========================
        modelBuilder.Entity<RekoRing>(entity =>
        {
            entity.HasMany(rr => rr.Admins)
             .WithMany()
             .UsingEntity(j => j.ToTable("RekoRingAdmins"));

            entity.HasMany(rr => rr.Producers)
             .WithMany()
             .UsingEntity(j => j.ToTable("RekoRingProducers"));
        });

        // =========================
        // Reviews relationships
        // =========================
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(r => r.ReviewGuid);

            entity.HasOne(r => r.TargetNavigation)
             .WithMany(p => p.ReceivedReviews)
             .HasForeignKey(r => r.ProducerGuid)
             .OnDelete(DeleteBehavior.Cascade); // Keep cascade delete for this relationship

            entity.HasOne(r => r.OriginNavigation)
             .WithMany(u => u.CreatedReviews)
             .HasForeignKey(r => r.OriginGuid)
             .OnDelete(DeleteBehavior.Restrict); // Change to Restrict to avoid multiple cascade paths

            entity.Property(r => r.Content).HasMaxLength(1000);
        });
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
