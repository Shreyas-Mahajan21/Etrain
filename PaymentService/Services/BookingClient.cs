namespace PaymentService.Services;

public class BookingClient
{
    private readonly HttpClient _client;
    private readonly string _secret;

    public BookingClient(HttpClient client, IConfiguration config)
    {
        _client = client;
        _secret = config["InternalApi:SharedSecret"]!;
    }

    public async Task<bool> ConfirmReservationAsync(string pnr, decimal paidAmount)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"/api/reservation/confirm/{pnr}");
        request.Headers.Add("X-Internal-Secret", _secret);
        request.Content = System.Net.Http.Json.JsonContent.Create(new { PaidAmount = paidAmount });
        var response = await _client.SendAsync(request);
        return response.IsSuccessStatusCode;
    }
}
