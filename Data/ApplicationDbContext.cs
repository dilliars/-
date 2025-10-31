using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DanceStudioAPI.Models;

namespace DanceStudioAPI.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<DanceStyle> DanceStyles { get; set; }
    public DbSet<ScheduleItem> ScheduleItems { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<Tariff> Tariffs { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<StudioInfo> StudioInfo { get; set; }
    public DbSet<Promotion> Promotions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure ApplicationUser
        builder.Entity<ApplicationUser>()
            .HasMany(u => u.Bookings)
            .WithOne(b => b.User)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ApplicationUser>()
            .HasMany(u => u.Attendances)
            .WithOne(a => a.User)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ApplicationUser>()
            .HasMany(u => u.Payments)
            .WithOne(p => p.User)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ApplicationUser>()
            .HasMany(u => u.Reviews)
            .WithOne(r => r.User)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ApplicationUser>()
            .HasMany(u => u.TaughtClasses)
            .WithOne(s => s.Trainer)
            .HasForeignKey(s => s.TrainerId)
            .OnDelete(DeleteBehavior.SetNull);

        // Configure ScheduleItem
        builder.Entity<ScheduleItem>()
            .HasOne(s => s.DanceStyle)
            .WithMany(d => d.ScheduleItems)
            .HasForeignKey(s => s.DanceStyleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ScheduleItem>()
            .HasMany(s => s.Bookings)
            .WithOne(b => b.ScheduleItem)
            .HasForeignKey(b => b.ScheduleItemId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ScheduleItem>()
            .HasMany(s => s.Attendances)
            .WithOne(a => a.ScheduleItem)
            .HasForeignKey(a => a.ScheduleItemId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure Payment
        builder.Entity<Payment>()
            .HasOne(p => p.Tariff)
            .WithMany(t => t.Payments)
            .HasForeignKey(p => p.TariffId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure decimal precision
        builder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);

        builder.Entity<Tariff>()
            .Property(t => t.Price)
            .HasPrecision(18, 2);

        builder.Entity<Promotion>()
            .Property(p => p.DiscountPercentage)
            .HasPrecision(5, 2);
    }
}

