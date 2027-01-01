using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IMatchingService
    {
        Task<List<MatchResultViewModel>> GetMatchesAsync(string currentUserId);
    }
}