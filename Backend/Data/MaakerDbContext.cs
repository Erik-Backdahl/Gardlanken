namespace Maaker.Data;

using Backend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public partial class MaakerDbContext : IdentityDbContext<ApplicationUser>
{
    public MaakerDbContext() { }

    public MaakerDbContext(DbContextOptions<MaakerDbContext> options)
        : base(options) { }

    public virtual DbSet<ApplicationUser> ApplicationUsers { get; set; } = null!;
    public virtual DbSet<DomainUser> DomainUsers { get; set; } = null!;
    public virtual DbSet<Producer> Producers { get; set; } = null!;
    public virtual DbSet<PlaceOfBusiness> PlaceOfBusinesses { get; set; } = null!;
    public virtual DbSet<RekoRing> RekoRings { get; set; } = null!;
    public virtual DbSet<Product> Products { get; set; } = null!;
    public virtual DbSet<Category> Categories { get; set; } = null!;
    public virtual DbSet<Review> Reviews { get; set; } = null!;
    public virtual DbSet<MapElement> MapElements { get; set; } = null!;
    public virtual DbSet<FollowProducer> FollowProducers { get; set; } = null!;
    public virtual DbSet<FollowPlaceOfBusiness> FollowPlaceOfBusinesses { get; set; } = null!; // was missing
    public virtual DbSet<OngoingOrder> OngoingOrders { get; set; } = null!; // was missing
    public virtual DbSet<Checkout> Checkouts { get; set; } = null!;
    public virtual DbSet<CheckoutItem> CheckoutItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================
        // Inheritance (TPT)
        // =========================
        modelBuilder.Entity<DomainUser>().ToTable("Users");
        modelBuilder.Entity<Producer>().ToTable("Producers");
        modelBuilder.Entity<PlaceOfBusiness>().ToTable("PlaceOfBusinesses");
        modelBuilder.Entity<RekoRing>().ToTable("RekoRings");

        // =========================
        // Owned types (NOT tables)
        // =========================
        modelBuilder.Entity<DomainUser>()
            .OwnsOne(u => u.OptionalUserParameters);

        modelBuilder.Entity<MapElement>()
            .OwnsOne(m => m.Location);

        modelBuilder.Entity<PlaceOfBusiness>()
            .OwnsOne(p => p.Coordinates);

        // =========================
        // ApplicationUser
        // =========================
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.UserName).HasMaxLength(256);
            entity.Property(u => u.Email).HasMaxLength(256);
            entity.Property(u => u.DomainUserGuid).HasMaxLength(36);
        });

        // =========================
        // DomainUser
        // =========================
        modelBuilder.Entity<DomainUser>(entity =>
        {
            entity.HasKey(u => u.UserGuid);
            entity.Property(u => u.DisplayName).HasMaxLength(100).HasDefaultValue("");
            entity.Property(u => u.FirstName).HasMaxLength(100);
            entity.Property(u => u.LastName).HasMaxLength(100);

            // One-to-one with Checkout — FK lives on Checkout side
            // Restrict to avoid cascade cycle
            entity.HasOne(u => u.Checkout)
                  .WithOne(c => c.User)
                  .HasForeignKey<Checkout>(c => c.UserGuid)
                  .OnDelete(DeleteBehavior.Restrict);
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
        // FollowPlaceOfBusiness
        // =========================
        modelBuilder.Entity<FollowPlaceOfBusiness>(b =>
        {
            b.HasKey(f => f.FollowGuid);

            b.HasOne(f => f.OriginNavigation)
            .WithMany(u => u.FollowingBusiness) // ✅ FIXED
            .HasForeignKey(f => f.OriginGuid)
            .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(f => f.FollowedNavigation)
            .WithMany(p => p.Followers) // ✅ FIXED
            .HasForeignKey(f => f.FollowGuid) // ✅ FIXED NAME
            .OnDelete(DeleteBehavior.Restrict);

            // ✅ Optional but STRONGLY recommended (prevents duplicate follows)
            b.HasIndex(f => new { f.OriginGuid, f.FollowGuid })
            .IsUnique();
        });

        // =========================
        // Category
        // =========================
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Title).HasMaxLength(100).IsRequired();
        });

        // =========================
        // Product
        // =========================
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductGuid);
            entity.Property(p => p.Title).HasMaxLength(100);
            entity.Property(p => p.ImagePath).HasMaxLength(500);
            entity.Property(p => p.Note).HasMaxLength(1000);
            entity.Property(p => p.PriceSek).HasColumnType("decimal(18,2)");

            entity.HasOne(p => p.OwnerNavigation)
                  .WithMany(o => o.Products)
                  .HasForeignKey(p => p.OwnerGuid)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.CategoryNavigation)
                  .WithMany(c => c.Products)
                  .HasForeignKey(p => p.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // OngoingOrder
        // =========================
        modelBuilder.Entity<OngoingOrder>(entity =>
        {
            entity.HasKey(o => o.OngoingOrderGuid);

            // All Restrict to avoid multiple cascade paths from DomainUser/Producer
            entity.HasOne(o => o.DomainUserNavigation)
                  .WithMany(u => u.OngoingOrders)
                  .HasForeignKey(o => o.UserGuid)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.ProducerNavigation)
                  .WithMany(p => p.OrdersPending)
                  .HasForeignKey(o => o.ProducerGuid)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.ProductNavigation)
                  .WithMany(p => p.OngoingOrders)
                  .HasForeignKey(o => o.ProductGuid)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // MapElement
        // =========================
        modelBuilder.Entity<MapElement>(entity =>
        {
            entity.HasKey(m => m.MapElementGuid);
            entity.Property(m => m.PlaceOfBusinessGuid).HasMaxLength(36);

            entity.HasOne(m => m.PlaceOfBusinessNavigation)
                  .WithOne(p => p.MapElementNavigation)
                  .HasForeignKey<MapElement>(m => m.PlaceOfBusinessGuid)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // =========================
        // PlaceOfBusiness
        // =========================
        modelBuilder.Entity<PlaceOfBusiness>(entity =>
        {
            entity.HasKey(p => p.PlaceOfBusinessGuid);
        });

        // =========================
        // RekoRing
        // =========================
        modelBuilder.Entity<RekoRing>(entity =>
        {
            // Both sides of many-to-many now wired up
            entity.HasMany(r => r.Producers)
                  .WithMany(p => p.RekoRings);

            entity.HasMany(r => r.Admins)
                  .WithMany(u => u.CurrentAdmin);
        });

        // =========================
        // Review
        // =========================
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(r => r.ReviewGuid);
            entity.Property(r => r.Content).HasMaxLength(1000);

            entity.HasOne(r => r.OriginNavigation)
                  .WithMany(u => u.CreatedReviews)
                  .HasForeignKey(r => r.OriginGuid)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.TargetNavigation)
                  .WithMany(p => p.ReceivedReviews)
                  .HasForeignKey(r => r.ProducerGuid)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // Checkout
        // =========================
        modelBuilder.Entity<Checkout>(entity =>
        {
            entity.ToTable("Checkouts");
            entity.HasKey(c => c.CheckoutGuid);

            // Relationship defined on DomainUser side — don't repeat HasOne(c => c.User) here
            entity.HasMany(c => c.Items)
                  .WithOne(i => i.Checkout)
                  .HasForeignKey(i => i.CheckoutGuid)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // =========================
        // CheckoutItem
        // =========================
        modelBuilder.Entity<CheckoutItem>(entity =>
        {
            entity.ToTable("CheckoutItems");
            entity.HasKey(ci => ci.CheckoutItemGuid);

            entity.HasIndex(ci => new { ci.CheckoutGuid, ci.ProductGuid }).IsUnique();
            entity.Property(ci => ci.Quantity).IsRequired();

            entity.HasOne(ci => ci.Product)
                  .WithMany()
                  .HasForeignKey(ci => ci.ProductGuid)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}