namespace BookingService.DTOs
{
    public class PaymentOutputDto
    {
        public decimal Amount { get; set; }
        public string ?Status { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}