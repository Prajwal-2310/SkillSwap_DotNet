using SkillSwap_Demo.Models;
using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface IUserSkillRepository
    {
        Task<List<UserSkill>> GetByUserIdAsync(string userId);

        Task<UserSkill?> GetByIdAsync(int id, string userId);

        Task<bool> ExistsAsync(
            string userId,
            int skillId,
            SkillType skillType,
            int? excludeId = null);

        Task AddAsync(UserSkill userSkill);

        Task DeleteAsync(UserSkill userSkill);

        Task SaveChangesAsync();
    }
}