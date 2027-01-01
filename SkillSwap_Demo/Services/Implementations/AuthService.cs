using Microsoft.AspNetCore.Identity;
using SkillSwap_Demo.DTOs.Auth;
using SkillSwap_Demo.Models;
//using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        //private readonly IUserRepository userRepository;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            //_userRepository = userRepository;
            _signInManager = signInManager;
        }


        public async Task<bool> LoginAsync(LoginViewModel loginModel)
        {
            var user = await _userManager.FindByEmailAsync(loginModel.Email);
            
            //Check User is Present
            if (user == null)
            {
                return false;
            }
            
            //Check User is Active or not
            if(!user.IsActive)
            {
                return false;
            }

            var result = await _signInManager.PasswordSignInAsync
                (
                    user.UserName!,
                    loginModel.Password,
                    loginModel.RememberMe,
                    lockoutOnFailure: false
                );

            return result.Succeeded;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<IdentityResult> RegisterAsync(RegisterUserDto dto)
        {
            var user = new ApplicationUser
            {
                FullName = dto.FullName,
                UserName = dto.Email,
                Email = dto.Email,
                Location = dto.Location,
                LearningMode = dto.LearningMode,
                Availability = dto.Availability,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            //Create User
            var result = await _userManager.CreateAsync(user, dto.Password);
            if(!result.Succeeded)
            {
                return result;
            }

            //Assign User Role
            var roleResult = await _userManager.AddToRoleAsync(user, "User");
            if(!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return roleResult;
            }
            return result;
        }
    }
}
