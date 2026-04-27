namespace PaymentService.Models;

public class Payment
{
    public int PaymentId { get; set; }

    public int ReservationId { get; set; }

    public decimal Amount { get; set; }

    public string? Status { get; set; } // Success / Failed

    public DateTime PaymentDate { get; set; }
}
