namespace MTOA.Entities;

public class AppSettings
{
    public required string AppSettingsId { get; set; }
    public required string FromEmail { get; set; }
    public string Deployment { get; set; } = "gpt-4.1";
    public required User User { get; set; }
    public required Tenant Tenant { get; set; }
}