using Microsoft.EntityFrameworkCore;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Workshop>(e =>
        {
            e.Property(w => w.Name).HasMaxLength(100).IsRequired();
            e.Property(w => w.City).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Email).HasMaxLength(200).IsRequired();
            e.Property(u => u.Name).HasMaxLength(100).IsRequired();
            e.Property(u => u.PasswordHash).IsRequired();
            e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);
            e.HasOne(u => u.Workshop)
                .WithMany(w => w.Users)
                .HasForeignKey(u => u.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
