using Microsoft.EntityFrameworkCore;
using BookingService.Models;

namespace BookingService.Data;

public class BookingDbContext : DbContext
{
    public BookingDbContext(DbContextOptions<BookingDbContext> options)
        : base(options) {}

    public DbSet<Reservation> Reservationss { get; set; }
    public DbSet<Passenger> Passengerss { get; set; }
    public DbSet<PassengerSeat> PassengerSeats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Passenger>()
            .HasOne(p => p.Reservation)
            .WithMany(r => r.Passengers)
            .HasForeignKey(p => p.ReservationId);
    }
}
