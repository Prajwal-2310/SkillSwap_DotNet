
using Microsoft.AspNetCore.Identity;
using SkillSwap_Demo.DTOs.User;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Services.Interfaces;

namespace SkillSwap_Demo.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // GET PROFILE
        public async Task<UserProfileDto?> GetProfileAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return null;

            return new UserProfileDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Location = user.Location,
                LearningMode = user.LearningMode,
                Availability = user.Availability,
                IsActive = user.IsActive
            };
        }

        // UPDATE PROFILE
        public async Task<UserProfileDto?> UpdateProfileAsync(
            string userId,
            UpdateProfileDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return null;

            user.FullName = dto.FullName;
            user.Location = dto.Location;
            user.LearningMode = dto.LearningMode;
            user.Availability = dto.Availability;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description))
                );
            }

            return await GetProfileAsync(userId);
        }

        // CHANGE PASSWORD
        public async Task<bool> ChangePasswordAsync(
            string userId,
            ChangePasswordDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return false;

            var result = await _userManager.ChangePasswordAsync(
                user,
                dto.CurrentPassword,
                dto.NewPassword
            );

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description))
                );
            }

            return true;
        }
    }
}
