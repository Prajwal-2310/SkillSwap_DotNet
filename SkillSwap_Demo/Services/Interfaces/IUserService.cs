using SkillSwap_Demo.Models;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IUserService
    {
        //Method to Fetch current logged in user
        public Task<ApplicationUser> GetMyProfileAsync();

        //Method to Update the Profile
        public Task<bool> UpdateMyProfileAsync(EditProfileViewModel model);

        //Method to Change Password
        Task<bool> ChangePasswordAsync(ChangePasswordViewModel model);
    }
}
