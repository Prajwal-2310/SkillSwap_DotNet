using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface IMatchingRepository
    {
        Task<List<ApplicationUser>> GetPotentialMatchesAsync(string currentUserId);
    }
}
