using SkillSwap_Demo.Models;

namespace SkillSwap_Demo.Repositories.Interfaces
{
    public interface IUserRepository
    {
        //Find User By ID
        Task<ApplicationUser?> GetByIdAsync(string UserId);
        
        //Find User By Email
        Task<ApplicationUser?> GetByEmailAsync(string Email);

        //Check User Exist or Not
        Task<bool> ExistsAsync(string  UserId);

        //Update User Info
        Task UpdateAsync(ApplicationUser User);

        Task<List<ApplicationUser>> GetActiveUsersExceptAsync(string userId);


    }
}
