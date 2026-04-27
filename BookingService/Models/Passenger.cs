using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BookingService.Models;

public class Passenger
{
    public int PassengerId { get; set; }

    public int ReservationId { get; set; }
    [JsonIgnore]
    public Reservation? Reservation { get; set; }

    public string? Name { get; set; }
    public string? Gender { get; set; }
    public int Age { get; set; }
    [NotMapped]
    public int SeatNumber { get; set; }

    [NotMapped]
    public string? Berth { get; set; }
    
    [NotMapped]
    public string ?CoachType { get; set; } 

    public PassengerSeat? Seat { get; set; }
}