using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;

namespace SkillSwap_Demo.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<bool> ExistsAsync(string userId)
        {
            return await _context.Users.AnyAsync(u => u.Id == userId);
        }

        public async Task<ApplicationUser?> GetByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<ApplicationUser?> GetByIdAsync(string userId)
        {
            return await _context.Users.FirstOrDefaultAsync(u=> u.Id == userId);
        }

        public async Task UpdateAsync(ApplicationUser user)
        {
            _context.Users.Update(user);

            await _context.SaveChangesAsync();
        }

        public async Task<List<ApplicationUser>> GetActiveUsersExceptAsync(string userId)
        {
            return await _context.Users
                .Where(u => u.IsActive && u.Id != userId)
                .OrderBy(u => u.FullName)
                .ToListAsync();
        }
    }
}
