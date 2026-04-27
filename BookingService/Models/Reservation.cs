namespace BookingService.Models;

public class Reservation
{
    public int ReservationId { get; set; }

    public string? PNR { get; set; }   // unique ticket id

    public int UserId { get; set; }
    public int TrainId { get; set; }

    public DateTime TravelDate { get; set; }

    public string? Status { get; set; } // PaymentPending / Confirmed / Cancelled

    public decimal TotalAmount { get; set; }

    public string? FromStation { get; set; }
    public string? ToStation { get; set; }
    public string? CoachType { get; set; }
    public string? UserEmail { get; set; }

    public List<Passenger> Passengers { get; set; } = new();
}