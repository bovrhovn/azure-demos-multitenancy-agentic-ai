namespace MTOA.Entities;

public class AppSettings
{
    public required string AppSettingsId { get; set; }
    public required string FromEmail { get; set; }
    public required User User { get; set; }
}