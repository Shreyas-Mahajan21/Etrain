using System.Text.Json.Serialization;

namespace BookingService.Models
{
    public class PassengerSeat
    {
        public int PassengerSeatId { get; set; }

        public int PassengerId { get; set; }
        [JsonIgnore]
        public Passenger? Passenger { get; set; }

        public int SeatNumber { get; set; }
        public string ?Berth { get; set; }
        public string ?CoachType { get; set; }
    }
}