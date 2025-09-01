using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Domain.Entities;

namespace Inva.LawMax.Infrastructure.Data;

public class LawMaxDbContext : DbContext
{
    public LawMaxDbContext(DbContextOptions<LawMaxDbContext> options) : base(options)
    {
    }

    public DbSet<Lawyer> Lawyers { get; set; }
    public DbSet<Case> Cases { get; set; }
    public DbSet<Hearing> Hearings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Lawyer configuration
        modelBuilder.Entity<Lawyer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Position).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Mobile).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(200);
        });

        // Case configuration
        modelBuilder.Entity<Case>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Number).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Year).IsRequired();
            entity.Property(e => e.LitigationDegree).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FinalVerdict).HasMaxLength(500);
            
            entity.HasOne(e => e.Lawyer)
                  .WithMany(e => e.Cases)
                  .HasForeignKey(e => e.LawyerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Hearing configuration
        modelBuilder.Entity<Hearing>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.Decision).IsRequired().HasMaxLength(500);
            
            entity.HasOne(e => e.Case)
                  .WithMany(e => e.Hearings)
                  .HasForeignKey(e => e.CaseId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
