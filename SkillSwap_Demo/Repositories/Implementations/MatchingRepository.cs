using SkillSwap_Demo.Data;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace SkillSwap_Demo.Repositories.Implementations
{
    public class MatchingRepository : IMatchingRepository
    {
        private readonly ApplicationDbContext _context;

        public MatchingRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<ApplicationUser>> GetPotentialMatchesAsync(string currentUserId)
        {
           return await _context.Users.Where(u => u.IsActive == true && u.Id != currentUserId)
                .Include(u => u.UserSkills.Where(us => us.Skill.IsActive))
                .ThenInclude(us => us.Skill)
                .ToListAsync();
        }
    }
}
