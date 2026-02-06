using Microsoft.EntityFrameworkCore;  
using WebApp.Domain.Entities; 

namespace WebApp.Infrastructure;

/// <summary>
/// Represents the application database context, responsible for managing entity configurations and database sessions.
/// </summary>
/// <param name="options"></param>
public partial class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Applies entity configurations from the containing assembly.
    /// </summary>
    /// <param name="modelBuilder"></param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Event>(b =>
        {
            b.HasKey(c => c.Id);
            b.Property(c => c.Name).IsRequired().HasMaxLength(200);
            b.Property(c => c.TotalCapacity).IsRequired();
            b.Property(c => c.AvailableCapacity).IsRequired();
        });
        modelBuilder.Entity<Reservation>(b =>
        {
            b.HasKey(i => i.Id);
            b.Property(i => i.Quantity).IsRequired();
            b.Property(i => i.Status).IsRequired();
            b.Property(i => i.ExpirationDate).IsRequired();
            b.HasOne(i => i.Event)
                .WithMany()
                .HasForeignKey(i => i.EventId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<Ticket>(b =>
        {
            b.HasKey(s => s.Id);
            b.Property(s => s.UniqueCode).IsRequired();
            b.Property(s => s.Status).IsRequired();
            b.HasOne(s => s.Reservation)
                .WithMany()
                .HasForeignKey(s => s.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}     