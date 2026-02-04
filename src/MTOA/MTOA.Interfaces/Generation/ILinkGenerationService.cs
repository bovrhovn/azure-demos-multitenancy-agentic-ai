using MTOA.Entities;

namespace MTOA.Interfaces.Generation;

public interface ILinkGenerationService
{
    Task<List<LinkGenerationModel>> GetLinksAsync(string category, List<string> topics);
    Task<string> GenerateSummaryAsync(params IEnumerable<string> links);
}