using System.Net.Http.Json;

namespace SampleRepo.Infrastructure;

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body);
}

public class EmailSender : IEmailSender
{
    private readonly IHttpClientFactory _httpFactory;
    public EmailSender(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;

    // Async method KHÔNG nhận CancellationToken parameter →
    // không thể cancel khi client disconnect → wasted resources.
    public async Task SendAsync(string to, string subject, string body)
    {
        using var client = _httpFactory.CreateClient("smtp");
        await client.PostAsJsonAsync("/send", new { to, subject, body });
    }
}
