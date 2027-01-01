
using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;

namespace SkillSwap_Demo.Repositories.Implementations
{
    public class UserSkillRepository : IUserSkillRepository
    {
        private readonly ApplicationDbContext _context;

        public UserSkillRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Add User Skill
        public async Task AddAsync(UserSkill userSkill)
        {
            await _context.UserSkills.AddAsync(userSkill);
            await _context.SaveChangesAsync();
        }

        // Delete User Skill
        public async Task DeleteAsync(int id)
        {
            var userSkill = await _context.UserSkills
                .FirstOrDefaultAsync(us => us.Id == id);

            if (userSkill != null)
            {
                _context.UserSkills.Remove(userSkill);
                await _context.SaveChangesAsync();
            }
        }

        // Check Existing User Skill
        public async Task<bool> ExistsAsync(
            string userId, int skillId, SkillType skillType)
        {
            return await _context.UserSkills.AnyAsync(
                us => us.UserId == userId &&
                      us.SkillId == skillId &&
                      us.SkillType == skillType);
        }

        // Get User Skill By Id
        public async Task<UserSkill?> GetByIdAsync(int id)
        {
            return await _context.UserSkills
                .FirstOrDefaultAsync(us => us.Id == id);
        }

        // Get All Skills For Particular User
        public async Task<List<UserSkill>> GetByUserIdAsync(string userId)
        {
            return await _context.UserSkills
                .Include(us => us.Skill)
                .Where(us => us.UserId == userId)
                .ToListAsync();
        }

        // Update User Skill
        public async Task UpdateAsync(UserSkill userSkill)
        {
            _context.UserSkills.Update(userSkill);
            await _context.SaveChangesAsync();
        }
    }
}
