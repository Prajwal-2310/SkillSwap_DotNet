
using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface IAdminUserRepository
    {
        // Retrieves all registered users.
        Task<List<ApplicationUser>> GetAllUsersAsync();

        // Retrieves a particular user using their Identity ID.
        Task<ApplicationUser?> GetByIdAsync(string userId);

        // Updates user information, including account activation status.
        Task UpdateAsync(ApplicationUser user);
    }
}
