using Microsoft.EntityFrameworkCore;
using SpendGuard.Api.Models;

namespace SpendGuard.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<CategoryLimit> Limits => Set<CategoryLimit>();
    public DbSet<Activity> Activities => Set<Activity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Enforce one limit per category
        modelBuilder.Entity<CategoryLimit>()
            .HasIndex(l => l.Category)
            .IsUnique();

        // ── Seed limits ───────────────────────────────────────────────────
        modelBuilder.Entity<CategoryLimit>().HasData(
            new CategoryLimit { Id = 1, Category = "Food & Dining",  LimitAmount = 50000, Period = "monthly", CreatedAt = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc) },
            new CategoryLimit { Id = 2, Category = "Transport",      LimitAmount = 20000, Period = "monthly", CreatedAt = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc) },
            new CategoryLimit { Id = 3, Category = "Entertainment",  LimitAmount = 15000, Period = "monthly", CreatedAt = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc) },
            new CategoryLimit { Id = 4, Category = "Shopping",       LimitAmount = 30000, Period = "monthly", CreatedAt = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc) }
        );

        // ── Seed activities ───────────────────────────────────────────────
        // Food & Dining — ₦39,000 / ₦50,000 = 78%  → On Track
        modelBuilder.Entity<Activity>().HasData(
            new Activity { Id = 1,  Category = "Food & Dining",  Description = "Chicken Republic",   Amount = 4500,  Date = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 2,  Category = "Food & Dining",  Description = "Cold Stone",          Amount = 3200,  Date = new DateTime(2026, 6, 3, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 3,  Category = "Food & Dining",  Description = "Domino's Pizza",      Amount = 8500,  Date = new DateTime(2026, 6, 5, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 4,  Category = "Food & Dining",  Description = "Shoprite Groceries",  Amount = 12000, Date = new DateTime(2026, 6, 7, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 5,  Category = "Food & Dining",  Description = "Mama Put",            Amount = 1800,  Date = new DateTime(2026, 6, 8, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 6,  Category = "Food & Dining",  Description = "KFC",                 Amount = 9000,  Date = new DateTime(2026, 6, 9, 0, 0, 0, DateTimeKind.Utc) },

            // Transport — ₦18,200 / ₦20,000 = 91%  → Warning
            new Activity { Id = 7,  Category = "Transport",      Description = "Bolt rides",          Amount = 5500,  Date = new DateTime(2026, 6, 2, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 8,  Category = "Transport",      Description = "Fuel",                Amount = 8000,  Date = new DateTime(2026, 6, 4, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 9,  Category = "Transport",      Description = "Bus fares",           Amount = 4700,  Date = new DateTime(2026, 6, 6, 0, 0, 0, DateTimeKind.Utc) },

            // Entertainment — ₦18,000 / ₦15,000 = 120%  → Exceeded
            new Activity { Id = 10, Category = "Entertainment",  Description = "Netflix & Showmax",   Amount = 5500,  Date = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 11, Category = "Entertainment",  Description = "Cinema tickets",      Amount = 6000,  Date = new DateTime(2026, 6, 3, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 12, Category = "Entertainment",  Description = "Spotify",             Amount = 3500,  Date = new DateTime(2026, 6, 5, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 13, Category = "Entertainment",  Description = "Gaming credits",      Amount = 3000,  Date = new DateTime(2026, 6, 8, 0, 0, 0, DateTimeKind.Utc) },

            // Shopping — ₦13,500 / ₦30,000 = 45%  → On Track
            new Activity { Id = 14, Category = "Shopping",       Description = "Jumia order",         Amount = 7500,  Date = new DateTime(2026, 6, 2, 0, 0, 0, DateTimeKind.Utc) },
            new Activity { Id = 15, Category = "Shopping",       Description = "Balogun market",      Amount = 6000,  Date = new DateTime(2026, 6, 7, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}
