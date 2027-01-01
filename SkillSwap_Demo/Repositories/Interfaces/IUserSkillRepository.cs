
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface IUserSkillRepository
    {
        // Get all skills for a particular user
        Task<List<UserSkill>> GetByUserIdAsync(string userId);

        // Get a particular UserSkill record
        Task<UserSkill?> GetByIdAsync(int id);

        // Check whether the user already has the same skill with the same type
        Task<bool> ExistsAsync(string userId, int skillId, SkillType skillType);

        // Add a new UserSkill
        Task AddAsync(UserSkill userSkill);

        // Update an existing UserSkill
        Task UpdateAsync(UserSkill userSkill);

        // Delete a UserSkill
        Task DeleteAsync(int id);
    }
}
