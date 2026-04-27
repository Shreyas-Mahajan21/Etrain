namespace BookingService.DTOs
{
    public class TicketEmailDto
    {
        public string Email { get; set; }
        public string PNR { get; set; }
        public string TrainName { get; set; }
        public string FromStation { get; set; }
        public string ToStation { get; set; }
        public DateTime TravelDate { get; set; }
        public string CoachType { get; set; }
        public List<PassengerTicketDto> Passengers { get; set; }
    }

    public class PassengerTicketDto
    {
        public string Name { get; set; }
        public string SeatNumber { get; set; }
        public string Berth { get; set; }
    }
}