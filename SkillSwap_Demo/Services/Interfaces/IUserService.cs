
using SkillSwap_Demo.DTOs.User;

namespace SkillSwap_Demo.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileDto?> GetProfileAsync(string userId);

        Task<UserProfileDto?> UpdateProfileAsync(
            string userId,
            UpdateProfileDto dto);

        Task<bool> ChangePasswordAsync(
            string userId,
            ChangePasswordDto dto);
    }
}
