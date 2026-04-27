using System.Net.Http.Json;

public interface IEmailClient
{
    Task SendWelcomeAsync(string name, string email);
}

public class EmailClient : IEmailClient
{
    private readonly HttpClient _client;

    public EmailClient(HttpClient client) => _client = client;

    public async Task SendWelcomeAsync(string name, string email)
    {
        await _client.PostAsJsonAsync("/api/email/welcome", new
        {
            To = email,
            Subject = "Welcome to RailRes!",
            Body = $"<h2>Welcome, {name}!</h2><p>Your account has been successfully created.</p>"
        });
    }
}
