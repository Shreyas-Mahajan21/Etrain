namespace BookingService.DTOs
{
    public class PassengerOutputDto
    {
        public string Name { get; set; }
        public string Gender { get; set; }
        public int Age { get; set; }

        public string SeatNumber { get; set; }
        public string Berth { get; set; }
        public string CoachType { get; set; }
    }
}