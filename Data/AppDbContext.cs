using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebTailor.Api.Entities;

namespace WebTailor.Api.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Database Tables

    public DbSet<UrgentRequest> tbl_UrgentRequest
        => Set<UrgentRequest>();

    public DbSet<TailorProfile> tbl_TailorProfile { get; set; }

    public DbSet<Offer> tbl_Offer { get; set; }

    public DbSet<Order> tbl_Order { get; set; }

    public DbSet<OrderGarment> tbl_OrderGarment { get; set; }

    public DbSet<GarmentMeasurement> tbl_GarmentMeasurement
    { get; set; }

    public DbSet<MeasurementTemplate> tbl_MeasurementTemplate
    { get; set; }

    public DbSet<MeasurementTemplateField>
        tbl_MeasurementTemplateField
    { get; set; }

    public DbSet<CustomerMeasurementProfile>
        tbl_CustomerMeasurementProfile
    { get; set; }

    public DbSet<CustomerMeasurementValue>
        tbl_CustomerMeasurementValue
    { get; set; }

    public DbSet<Review> tbl_Review { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);


        // ==========================================
        // TAILOR PROFILE
        // ==========================================

        builder.Entity<TailorProfile>()
            .HasOne(t => t.User)
            .WithOne()
            .HasForeignKey<TailorProfile>(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);


        // ==========================================
        // OFFER MANAGEMENT
        // ==========================================

        builder.Entity<Offer>()
            .HasOne(o => o.UrgentRequest)
            .WithMany()
            .HasForeignKey(o => o.UrgentRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Offer>()
            .HasOne(o => o.TailorProfile)
            .WithMany()
            .HasForeignKey(o => o.TailorProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Offer>()
            .HasIndex(o => new
            {
                o.UrgentRequestId,
                o.TailorProfileId
            })
            .IsUnique();

        builder.Entity<Offer>()
            .Property(o => o.Price)
            .HasPrecision(18, 2);


        // ==========================================
        // ORDER MANAGEMENT
        // ==========================================

        builder.Entity<Order>()
            .HasOne(o => o.UrgentRequest)
            .WithOne()
            .HasForeignKey<Order>(o => o.UrgentRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne(o => o.Offer)
            .WithOne()
            .HasForeignKey<Order>(o => o.OfferId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany()
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne(o => o.TailorProfile)
            .WithMany()
            .HasForeignKey(o => o.TailorProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasIndex(o => o.UrgentRequestId)
            .IsUnique()
            .HasFilter("[UrgentRequestId] IS NOT NULL");

        builder.Entity<Order>()
            .HasIndex(o => o.OfferId)
            .IsUnique()
            .HasFilter("[OfferId] IS NOT NULL");

        builder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasPrecision(18, 2);

        builder.Entity<Order>()
            .Property(o => o.AdvanceAmount)
            .HasPrecision(18, 2);


        // ==========================================
        // ORDER GARMENTS
        // ==========================================

        builder.Entity<OrderGarment>()
            .HasOne(g => g.Order)
            .WithMany()
            .HasForeignKey(g => g.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<OrderGarment>()
            .Property(g => g.StitchingCharges)
            .HasPrecision(18, 2);


        // ==========================================
        // GARMENT MEASUREMENTS
        // ==========================================

        builder.Entity<GarmentMeasurement>()
            .HasOne(m => m.OrderGarment)
            .WithMany()
            .HasForeignKey(m => m.OrderGarmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<GarmentMeasurement>()
            .Property(m => m.MeasurementValue)
            .HasPrecision(8, 2);

        builder.Entity<GarmentMeasurement>()
            .HasIndex(m => new
            {
                m.OrderGarmentId,
                m.MeasurementName
            })
            .IsUnique();


        // ==========================================
        // MEASUREMENT TEMPLATES
        // ==========================================

        builder.Entity<MeasurementTemplate>()
            .HasOne(t => t.TailorProfile)
            .WithMany()
            .HasForeignKey(t => t.TailorProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<MeasurementTemplateField>()
            .HasOne(f => f.MeasurementTemplate)
            .WithMany()
            .HasForeignKey(f => f.MeasurementTemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<MeasurementTemplateField>()
            .HasIndex(f => new
            {
                f.MeasurementTemplateId,
                f.FieldName
            })
            .IsUnique();

        builder.Entity<MeasurementTemplate>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_MeasurementTemplate_Ownership",
                @"([IsSystemTemplate] = 1
                   AND [TailorProfileId] IS NULL)
                  OR
                  ([IsSystemTemplate] = 0
                   AND [TailorProfileId] IS NOT NULL)"
            ));


        // ==========================================
        // CUSTOMER MEASUREMENT PROFILES
        // ==========================================

        builder.Entity<CustomerMeasurementProfile>()
            .HasOne(p => p.TailorProfile)
            .WithMany()
            .HasForeignKey(p => p.TailorProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CustomerMeasurementProfile>()
            .HasOne(p => p.Customer)
            .WithMany()
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CustomerMeasurementValue>()
            .HasOne(v => v.CustomerMeasurementProfile)
            .WithMany()
            .HasForeignKey(v => v.CustomerMeasurementProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<CustomerMeasurementValue>()
            .Property(v => v.MeasurementValue)
            .HasPrecision(8, 2);

        builder.Entity<CustomerMeasurementValue>()
            .HasIndex(v => new
            {
                v.CustomerMeasurementProfileId,
                v.MeasurementName
            })
            .IsUnique();

        builder.Entity<CustomerMeasurementProfile>()
            .HasIndex(p => new
            {
                p.TailorProfileId,
                p.CustomerId,
                p.GarmentType
            })
            .IsUnique()
            .HasFilter("[CustomerId] IS NOT NULL");


        // ==========================================
        // REVIEWS AND RATINGS
        // ==========================================

        builder.Entity<Review>()
            .HasIndex(r => r.OrderId)
            .IsUnique();

        builder.Entity<Review>()
            .HasOne(r => r.Order)
            .WithMany()
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
            .HasOne(r => r.Customer)
            .WithMany()
            .HasForeignKey(r => r.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Review>()
            .HasOne(r => r.TailorProfile)
            .WithMany()
            .HasForeignKey(r => r.TailorProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ensure rating remains between 1 and 5

        builder.Entity<Review>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_Review_Rating",
                "[Rating] >= 1 AND [Rating] <= 5"
            ));
    }
}