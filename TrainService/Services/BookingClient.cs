public class BookingClient
{
    private readonly HttpClient _client;
    public BookingClient(HttpClient client) { _client = client; }

    public async Task<int> GetBookedSeats(int trainId, DateTime date, string coachType)
    {
        try
        {
            var result = await _client.GetFromJsonAsync<AvailabilityResponse>(
                $"/api/reservation/availability?trainId={trainId}&date={date:yyyy-MM-dd}&coachType={coachType}");

            return result?.BookedSeats ?? 0;
        }
        catch
        {
            // If BookingService is unavailable, return 0 booked seats
            return 0;
        }
    }
}

public class AvailabilityResponse
{
    public int BookedSeats { get; set; }
}