namespace MTOA.Interfaces.Generation;

public interface IRecommendationService
{
    Task<IReadOnlyList<string>> GetRecommendationsAsync(string input, int maxResults = 5);
}