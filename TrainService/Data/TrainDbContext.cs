using Microsoft.EntityFrameworkCore;
using TrainService.Models;

namespace TrainService.Data;

public class TrainDbContext : DbContext
{
    public TrainDbContext(DbContextOptions<TrainDbContext> options)
        : base(options) {}

    public DbSet<Train> Trainss { get; set; }
    public DbSet<trRoute> Routes { get; set; }
    public DbSet<Station> Stations { get; set; }
    public DbSet<Coach> Coaches { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<trRoute>()
            .HasOne(r => r.Train)
            .WithMany(t => t.Routes)
            .HasForeignKey(r => r.TrainId)
            .OnDelete(DeleteBehavior.Cascade);
        
        
            modelBuilder.Entity<Coach>()
            .HasOne(c => c.Train)
            .WithMany(t => t.Coaches)
            .HasForeignKey(c => c.TrainId)
            .OnDelete(DeleteBehavior.Cascade);

    }

}