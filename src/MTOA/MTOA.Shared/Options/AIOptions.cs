using System.ComponentModel.DataAnnotations;

namespace MTOA.Shared.Options;

public class AIOptions
{
    public const string SectionName = "AI";
    [Required(ErrorMessage = "AI endpoint is required.")]
    public string DeploymentName { get; set; } = "gpt-4.1";
}