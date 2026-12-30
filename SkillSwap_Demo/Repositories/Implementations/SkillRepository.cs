using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;

namespace SkillSwap_Demo.Repositories.Implementations
{
    public class SkillRepository : ISkillRepository
    {
        private readonly ApplicationDbContext _context;

        public SkillRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Skill>> GetAllAsync()
        {
            return await _context.Skills
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<List<Skill>> GetActiveAsync()
        {
            return await _context.Skills
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Skill?> GetByIdAsync(int id)
        {
            return await _context.Skills
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<bool> ExistsByNameAsync(
            string name,
            int? excludeId = null)
        {
            string normalizedName = name.Trim().ToLower();

            return await _context.Skills.AnyAsync(s =>
                s.Name.ToLower() == normalizedName &&
                (!excludeId.HasValue || s.Id != excludeId.Value));
        }

        public async Task AddAsync(Skill skill)
        {
            await _context.Skills.AddAsync(skill);
        }

        public Task UpdateAsync(Skill skill)
        {
            _context.Skills.Update(skill);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsActiveAsync(int id)
        {
            return await _context.Skills
                .AnyAsync(s => s.Id == id && s.IsActive);
        }
    }
}