using Microsoft.Extensions.Logging;

namespace CQRS.Sample.Application.Services.Emails;

public class FakeEmailService: IEmailService
{
    private readonly ILogger<FakeEmailService> _logger;

    public FakeEmailService(ILogger<FakeEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string to, string subject, string body)
    {
        _logger.LogInformation(
            "--- EMAIL: {subject} created --- \n" +
            "To: {to} \n" +
            "Subject:  {subject} --- \n" +
            "{body} --- \n"
        );
        
        return Task.CompletedTask;
    }
}