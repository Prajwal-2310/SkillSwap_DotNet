
using Microsoft.EntityFrameworkCore;
using SkillSwap_Demo.Data;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;

namespace SkillSwap_Demo.Repositories.Implementations
{
    public class AdminUserRepository : IAdminUserRepository
    {
        private readonly ApplicationDbContext _context;

        // Inject ApplicationDbContext.
        public AdminUserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Retrieves all registered users from the database.
        public async Task<List<ApplicationUser>> GetAllUsersAsync()
        {
            return await _context.Users
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        // Retrieves a particular user using their Identity ID.
        public async Task<ApplicationUser?> GetByIdAsync(string userId)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        // Updates user information in the database.
        public async Task UpdateAsync(ApplicationUser user)
        {
            _context.Users.Update(user);

            await _context.SaveChangesAsync();
        }
    }
}
