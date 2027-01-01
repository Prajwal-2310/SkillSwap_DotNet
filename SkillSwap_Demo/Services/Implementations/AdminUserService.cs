
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using SkillSwap_Demo.DTOs.Common;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Implementations
{
    public class AdminUserService : IAdminUserService
    {
        private readonly IAdminUserRepository _adminUserRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AdminUserService(
            IAdminUserRepository adminUserRepository,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor)
        {
            _adminUserRepository = adminUserRepository;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        // Retrieves the currently logged-in Admin's ID.
        private string? GetCurrentAdminId()
        {
            return _httpContextAccessor.HttpContext?
                .User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // Retrieves all registered users with their assigned roles.
        public async Task<List<AdminUserViewModel>> GetAllUsersAsync()
        {
            var users = await _adminUserRepository.GetAllUsersAsync();

            var result = new List<AdminUserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                result.Add(MapToViewModel(user, roles.FirstOrDefault() ?? "User"));
            }

            return result;
        }

        // Retrieves details of a particular user.
        public async Task<AdminUserViewModel?> GetUserByIdAsync(string userId)
        {
            var user = await _adminUserRepository.GetByIdAsync(userId);

            if (user == null)
                return null;

            var roles = await _userManager.GetRolesAsync(user);

            return MapToViewModel(user, roles.FirstOrDefault() ?? "User");
        }

        // Activates or deactivates a user's account.
        public async Task<ServiceResult> ToggleUserStatusAsync(string userId)
        {
            var currentAdminId = GetCurrentAdminId();

            if (string.IsNullOrEmpty(currentAdminId))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Admin authentication required."
                };
            }

            // Prevent Admin from deactivating their own account.
            if (currentAdminId == userId)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "You cannot deactivate your own account."
                };
            }

            var user = await _adminUserRepository.GetByIdAsync(userId);

            if (user == null)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "User not found."
                };
            }

            // Do not allow this operation to modify another Admin.
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "You cannot change another Admin's account status."
                };
            }

            user.IsActive = !user.IsActive;

            await _adminUserRepository.UpdateAsync(user);

            // Keep Identity's lockout state aligned with account status.
            if (user.IsActive)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(
                    user,
                    DateTimeOffset.MaxValue);
            }

            return new ServiceResult
            {
                Success = true,
                Message = user.IsActive
                    ? "User account activated successfully."
                    : "User account deactivated successfully."
            };
        }

        // Converts ApplicationUser entity into AdminUserViewModel.
        private static AdminUserViewModel MapToViewModel(
            ApplicationUser user,
            string role)
        {
            return new AdminUserViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Location = user.Location,
                LearningMode = user.LearningMode,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                Role = role
            };
        }
    }
}
