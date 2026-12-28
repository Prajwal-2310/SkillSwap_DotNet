
using Microsoft.AspNetCore.Identity;
using SkillSwap_Demo.DTOs.Auth;
using SkillSwap_Demo.Models;
using SkillSwap_Demo.Services.Interfaces;

namespace SkillSwap_Demo.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // REGISTER
        public async Task<AuthResponseDto> RegisterAsync(
            RegisterRequestDto dto)
        {
            // Check whether email already exists
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Email is already registered."
                };
            }

            // Create new user
            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FullName = dto.FullName,
                IsActive = true
            };

            // Identity automatically hashes the password
            var result = await _userManager.CreateAsync(
                user,
                dto.Password
            );

            if (!result.Succeeded)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = string.Join(
                        ", ",
                        result.Errors.Select(e => e.Description)
                    )
                };
            }

            // Assign default User role
            var roleResult = await _userManager.AddToRoleAsync(
                user,
                "User"
            );

            if (!roleResult.Succeeded)
            {
                // Roll back user creation if role assignment fails
                await _userManager.DeleteAsync(user);

                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Unable to assign user role."
                };
            }

            return new AuthResponseDto
            {
                Success = true,
                Message = "Registration successful.",
                User = new UserDetailsDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email!,
                    Role = "User"
                }
            };
        }

        // LOGIN
        public async Task<AuthResponseDto> LoginAsync(
            LoginRequestDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            // Check account status
            if (!user.IsActive)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Your account is inactive."
                };
            }

            // Verify password and create authentication cookie
            var result = await _signInManager.PasswordSignInAsync(
                user,
                dto.Password,
                dto.RememberMe,
                lockoutOnFailure: true
            );

            if (!result.Succeeded)
            {
                return new AuthResponseDto
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            var roles = await _userManager.GetRolesAsync(user);

            return new AuthResponseDto
            {
                Success = true,
                Message = "Login successful.",
                User = new UserDetailsDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email!,
                    Role = roles.FirstOrDefault() ?? "User"
                }
            };
        }

        // LOGOUT
        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
