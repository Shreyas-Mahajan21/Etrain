// using System.Net.Http.Json;

// namespace BookingService.Services;

// public class PaymentClient
// {
//     private readonly HttpClient _client;

//     public PaymentClient(HttpClient client)
//     {
//         _client = client;
//     }

//     public async Task<PaymentResponse> PayAsync(int reservationId, decimal amount)
//     {
//         var url = $"/api/payment?reservationId={reservationId}&amount={amount}";

//         var response = await _client.PostAsync(url, null);

//         if (!response.IsSuccessStatusCode)
//             return null;

//         return await response.Content.ReadFromJsonAsync<PaymentResponse>();
//     }
// }

// public class PaymentResponse
// {
//     public int ReservationId { get; set; }
//     public decimal Amount { get; set; }
//     public string? Status { get; set; }
//     public DateTime PaymentDate { get; set; }
// }
using System.Net.Http.Json;

namespace BookingService.Services;

public class PaymentClient
{
    private readonly HttpClient _client;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public PaymentClient(HttpClient client, IHttpContextAccessor httpContextAccessor)
    {
        _client = client;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<PaymentResponse?> PayAsync(int reservationId, decimal amount)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/payment")
        {
            Content = JsonContent.Create(new { ReservationId = reservationId, Amount = amount })
        };

        // Forward JWT token from BookingService → PaymentService
        var token = _httpContextAccessor.HttpContext!
                    .Request.Headers["Authorization"].ToString();

        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Add("Authorization", token);

        var response = await _client.SendAsync(request);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<PaymentResponse>();
    }

    public async Task<PaymentResponse?> GetByReservationIdAsync(int reservationId)
    {
        try
        {
            return await _client.GetFromJsonAsync<PaymentResponse>($"/api/payment/{reservationId}");
        }
        catch
        {
            return null;
        }
    }
}

public class PaymentResponse
{
    public int ReservationId { get; set; }
    public decimal Amount { get; set; }
    public string? Status { get; set; }
    public DateTime PaymentDate { get; set; }
}