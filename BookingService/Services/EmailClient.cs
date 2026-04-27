using System.Net.Http.Json;
using BookingService.DTOs;

namespace BookingService.Services
{
    public class EmailClient
    {
        private readonly HttpClient _client;

        public EmailClient(HttpClient client)
        {
            _client = client;
        }

        public async Task SendTicketAsync(TicketEmailDto dto)
        {
            await _client.PostAsJsonAsync("/api/email/send", dto);
        }

        public async Task SendCancellationAsync(string email, string pnr, string trainName, DateTime travelDate)
        {
            await _client.PostAsJsonAsync("/api/email/welcome", new
            {
                To = email,
                Subject = $"Ticket Cancelled - PNR {pnr}",
                Body = $"<h2>Your ticket has been cancelled.</h2><p>PNR: <b>{pnr}</b><br/>Train: {trainName}<br/>Travel Date: {travelDate:dd MMM yyyy}</p><p>Your seat is now available for others to book.</p>"
            });
        }
    }
}