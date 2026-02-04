using Azure;
using Azure.Communication.Email;
using Microsoft.Extensions.Logging;
using MTOA.Interfaces.General;

namespace MTOA.GeneralServices;

public class AcsEmailService(string connectionString, ILogger logger) : IEmailService
{
    public async Task<bool> SendEmailAsync(string from, string to, string subject, string body)
    {
        logger.LogInformation("Sending email from {From} to {To} with subject {Subject}", from, to, subject);
        var emailClient = new EmailClient(connectionString);

        try
        {
            await emailClient.SendAsync(
                WaitUntil.Completed,
                from,
                to,
                subject,
                body);
            logger.LogInformation("Email sent successfully to {To}", to);
            return true;
        }
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return false;
        }
    }
}