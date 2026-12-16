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
    public DbSet<ClaimCase> ClaimCases => Set<ClaimCase>();
    public DbSet<CaseEvent> CaseEvents => Set<CaseEvent>();
    public DbSet<Decision> Decisions => Set<Decision>();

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

        modelBuilder.Entity<ClaimCase>(e =>
        {
            e.ToTable("ClaimCases");
            e.Property(c => c.CaseNumber).HasMaxLength(20);
            e.Property(c => c.Vin).HasMaxLength(17).IsRequired();
            e.Property(c => c.CarModel).HasMaxLength(50).IsRequired();
            e.Property(c => c.FaultDescription).HasMaxLength(2000).IsRequired();
            e.Property(c => c.EstimatedCost).HasPrecision(12, 2);
            e.Property(c => c.ProposedType).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.FinalType).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.Status).HasConversion<string>().HasMaxLength(30);
            e.HasIndex(c => c.Status);
            // Om två handläggare tar samma ärende samtidigt sparas bara det första (409 för den andra).
            e.Property(c => c.AssignedToId).IsConcurrencyToken();
            e.HasOne(c => c.Workshop).WithMany().HasForeignKey(c => c.WorkshopId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.CreatedBy).WithMany().HasForeignKey(c => c.CreatedById).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.AssignedTo).WithMany().HasForeignKey(c => c.AssignedToId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(c => c.Events).WithOne().HasForeignKey(ev => ev.CaseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.Decision).WithOne().HasForeignKey<Decision>(d => d.CaseId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CaseEvent>(e =>
        {
            e.Property(ev => ev.EventType).HasConversion<string>().HasMaxLength(30);
            e.Property(ev => ev.FromStatus).HasConversion<string>().HasMaxLength(30);
            e.Property(ev => ev.ToStatus).HasConversion<string>().HasMaxLength(30);
            e.Property(ev => ev.Comment).HasMaxLength(2000);
            e.HasOne(ev => ev.User).WithMany().HasForeignKey(ev => ev.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Decision>(e =>
        {
            e.HasIndex(d => d.CaseId).IsUnique();
            e.Property(d => d.Outcome).HasConversion<string>().HasMaxLength(30);
            e.Property(d => d.ApprovedAmount).HasPrecision(12, 2);
            e.Property(d => d.Motivation).HasMaxLength(2000).IsRequired();
            e.HasOne(d => d.DecidedBy).WithMany().HasForeignKey(d => d.DecidedById).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(d => d.ApprovedByTeamLead).WithMany().HasForeignKey(d => d.ApprovedByTeamLeadId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
