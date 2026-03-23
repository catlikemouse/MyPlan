using MyPlan.Api.Models.DTOs;

namespace MyPlan.Api.Services;

public interface IAiService
{
    Task<AiSuggestionDto> GetSuggestionsAsync(int planId);
    Task SaveFeedbackAsync(int planId, string feedback);
}
