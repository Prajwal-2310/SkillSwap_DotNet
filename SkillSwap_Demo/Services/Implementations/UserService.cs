using Microsoft.AspNetCore.Identity;
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;
using System.Security.Claims;

namespace SkillSwap_Demo.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;


        public UserService(IUserRepository userRepository, IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManager)
        {
            _userRepository = userRepository;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordViewModel model)
        {
            var userId = _httpContextAccessor.HttpContext?.User?
               .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return false;
            }

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword!, model.NewPassword!);

            if (result.Succeeded)
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        public async Task<ApplicationUser?> GetMyProfileAsync()
        {
            //Get the Logged In user
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if(string.IsNullOrEmpty(userId))
            {
                return null;
            }

            return await _userRepository.GetByIdAsync(userId);

        }

        public async Task<bool> UpdateMyProfileAsync(EditProfileViewModel model)
        {
            var userId = _httpContextAccessor.HttpContext?.User?
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return false;
            }

            var user = await _userRepository.GetByIdAsync(userId);

            //Check Weather the user exist or not
            if(user == null)
            {
                return false;
            }

            if(!string.IsNullOrWhiteSpace(model.FullName))
            {
                user.FullName = model.FullName.Trim();
            }

            if (!string.IsNullOrWhiteSpace(model.Location))
            {
                user.Location = model.Location.Trim();
            }

            if (model.LearningMode.HasValue &&
                    Enum.IsDefined(typeof(LearningMode), model.LearningMode.Value))
            {
                user.LearningMode = model.LearningMode.Value;
            }

            if (!string.IsNullOrWhiteSpace(model.Availability))
            {
                user.Availability = model.Availability.Trim();
            }

            await _userRepository.UpdateAsync(user);

            return true;

        }

       
    }
}
