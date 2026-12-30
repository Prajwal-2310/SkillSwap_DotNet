using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Enums;

namespace SkillSwap_Demo.Repositories.Implementations
{
    public class UserSkillRepository : IUserSkillRepository
    {
        private readonly ApplicationDbContext _context;

        public UserSkillRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserSkill>> GetByUserIdAsync(string userId)
        {
            return await _context.UserSkills
                .Include(us => us.Skill)
                .Where(us => us.UserId == userId)
                .OrderBy(us => us.Skill.Name)
                .ToListAsync();
        }

        public async Task<UserSkill?> GetByIdAsync(int id, string userId)
        {
            return await _context.UserSkills
                .Include(us => us.Skill)
                .FirstOrDefaultAsync(us =>
                    us.Id == id && us.UserId == userId);
        }

        public async Task<bool> ExistsAsync(
            string userId,
            int skillId,
            SkillType skillType,
            int? excludeId = null)
        {
            return await _context.UserSkills.AnyAsync(us =>
                us.UserId == userId &&
                us.SkillId == skillId &&
                us.SkillType == skillType &&
                (!excludeId.HasValue || us.Id != excludeId.Value));
        }

        public async Task AddAsync(UserSkill userSkill)
        {
            await _context.UserSkills.AddAsync(userSkill);
        }

        public Task DeleteAsync(UserSkill userSkill)
        {
            _context.UserSkills.Remove(userSkill);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}