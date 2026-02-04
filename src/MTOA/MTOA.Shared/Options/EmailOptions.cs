using System.ComponentModel.DataAnnotations;

namespace MTOA.Shared.Options;

public class EmailOptions
{
    public const string SectionName = "Email";
    [Required(ErrorMessage = "ConnectionString is required")]
    public required string ConnectionString { get; set; }
}