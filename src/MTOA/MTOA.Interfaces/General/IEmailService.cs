namespace MTOA.Interfaces.General;

public interface IEmailService
{
    Task<bool> SendEmailAsync(string from, string to, string subject, string body);
}