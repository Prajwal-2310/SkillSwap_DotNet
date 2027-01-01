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

        //Add skill
        public async Task AddAsync(Skill skill)
        {
            await _context.Skills.AddAsync(skill);

            await _context.SaveChangesAsync(); 
        }

        //Chcek Skill Exist or not
        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Skills.AnyAsync(s => s.Name == name);
        }

        public async Task<bool> ExistsByNameAsync(string name, int excludeSkillId)
        {
            return await _context.Skills.AnyAsync(s => s.Name == name && s.Id != excludeSkillId);
        }

        //Get only active skills
        public async Task<List<Skill>> GetActiveSkillsAsync()
        {
            return await _context.Skills.Where(s => s.IsActive).ToListAsync();
        }

        //Get all the skills
        public async Task<List<Skill>> GetAllAsync()
        {
            return await _context.Skills.ToListAsync();
        }

        //Get the skill by id
        public async Task<Skill?> GetByIdAsync(int id)
        {
            return await _context.Skills.FirstOrDefaultAsync(s => s.Id == id);
        }

        //Update skill
        public async Task UpdateAsync(Skill skill)
        {
            _context.Skills.Update(skill);
            await _context.SaveChangesAsync();
        }
    }
}
