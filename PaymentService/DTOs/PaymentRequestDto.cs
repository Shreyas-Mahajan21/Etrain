using System.ComponentModel.DataAnnotations;

namespace PaymentService.Dtos;

public class PaymentRequestDto
{
    [Required(ErrorMessage = "ReservationId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "ReservationId must be a positive number.")]
    public int ReservationId { get; set; }

    [Required(ErrorMessage = "Amount is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "PNR is required.")]
    [StringLength(8, MinimumLength = 8, ErrorMessage = "PNR must be exactly 8 characters.")]
    [RegularExpression("^[A-Z0-9]{8}$", ErrorMessage = "PNR must be 8 uppercase alphanumeric characters.")]
    public string PNR { get; set; } = string.Empty;
}
