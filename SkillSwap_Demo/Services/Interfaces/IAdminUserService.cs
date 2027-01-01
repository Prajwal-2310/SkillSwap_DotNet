
using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IAdminUserService
    {
        // Retrieves all registered users for Admin management.
        Task<List<AdminUserViewModel>> GetAllUsersAsync();

        // Retrieves details of a particular user.
        Task<AdminUserViewModel?> GetUserByIdAsync(string userId);

        // Activates or deactivates a user's account.
        Task<ServiceResult> ToggleUserStatusAsync(string userId);
    }
}
