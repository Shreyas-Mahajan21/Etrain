namespace BookingService.DTOs
{
    public class ReservationOutputDto
    {
        public int ReservationId { get; set; }
        public string PNR { get; set; }
        public string Status { get; set; }
        public DateTime TravelDate { get; set; }
        public decimal TotalAmount { get; set; }

        public List<PassengerOutputDto> Passengers { get; set; }
        public PaymentOutputDto? Payment { get; set; }
    }
}